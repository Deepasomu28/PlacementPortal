
using Core.Entities;
using Core.Models;
using naariBazaar.Helper;
using naariBazaar.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
namespace naariBazaar.Controllers
{
    public class BaseController : Controller
    {
        #region Initialization
        protected string baseApiUrl;
        protected bool IsAPIResponseEncrypt;
        private IConfiguration configuration;
        private IHttpClientFactory httpClient;
        private ICompositeViewEngine viewEngineConfig;
        private IOptions<LogInfo> logSetting;
        private IOptions<JwtSetting> jwtConfig;
        private readonly IConfiguration configData;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly ICompositeViewEngine viewEngineData;
        private readonly LogInfo logData;
        private readonly JwtSetting jwtData;
        public SessionManager sessionData { get; set; }
        public BaseController(IConfiguration configuration, IHttpClientFactory httpClient, ICompositeViewEngine viewEngineConfig
            , IOptions<LogInfo> logSetting, IOptions<JwtSetting> jwtSetting, SessionManager sessionManager)
        {
            configData = configuration;
            baseApiUrl = Conversion.ToString(configData["BaseApiUrl"]);
            IsAPIResponseEncrypt = Conversion.ToBool(configData["IsAPIResponseEncrypt"]);
            httpClientFactory = httpClient;
            viewEngineData = viewEngineConfig;
            logData = logSetting.Value;
            jwtData = jwtSetting.Value;
            sessionData = sessionManager;
        }
     
        #endregion

        #region API related codes
        private void SetHttpClientProperties(HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri(baseApiUrl + "/api/");
            httpClient.Timeout = new TimeSpan(0, 1000, 0);
            httpClient.DefaultRequestHeaders.Clear();
        }

        public async Task<ResultInfo> CallAPI(string url, dynamic model, string authToken, HttpMethod apiMethod)
        {
            ResultInfo apiResponse = new ResultInfo();

            try
            {
                using (HttpClient httpClient = httpClientFactory.CreateClient("HttpClient"))
                {
                    SetHttpClientProperties(httpClient);

                    var request = new HttpRequestMessage(apiMethod, url);
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    if (model != null)
                    {
                        string inputjsonData = JsonConvert.SerializeObject(model);
                        inputjsonData = EncryptionInfo.EncryptString(inputjsonData);

                        //var inputData = new
                        //{
                        //    inputjsonData = inputjsonData
                        //};
                        request.Content = new StringContent(JsonConvert.SerializeObject(inputjsonData));
                        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    }


                    if (!string.IsNullOrEmpty(authToken))
                    {
                        request.Headers.Add("Authorization", $"Bearer {authToken}");
                    }

                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                    var response = await httpClient.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrEmpty(content))
                    {
                        apiResponse = JsonConvert.DeserializeObject<ResultInfo>(content);

                        if (IsAPIResponseEncrypt && !string.IsNullOrEmpty(apiResponse.EncryptedData))
                        {
                            apiResponse.Data = EncryptionInfo.DecryptString(apiResponse.EncryptedData);
                        }
                    }
                }
            }
            catch (HttpRequestException)
            {
                // 🚫 No internet / API unreachable
                apiResponse.StatusCode = HttpStatusCode.ServiceUnavailable;
                apiResponse.Status = ResultStatus.Error;
                apiResponse.Message = "No Internet Connection";
            }
            catch (TaskCanceledException)
            {
                // ⏱ Timeout
                apiResponse.StatusCode = HttpStatusCode.RequestTimeout;
                apiResponse.Status = ResultStatus.Error;
                apiResponse.Message = "Network timeout. Please check your internet.";
            }
            catch (Exception ex)
            {
                apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                apiResponse.Status = ResultStatus.Exception;
                apiResponse.Message = "Something went wrong";
                logData.WriteErrorLog(ex, true);
            }

            return apiResponse;
        }
        #endregion

        #region Controller related methods

        public bool IsValidToken(string cookieToken, string requestedToken)
        {
            //return cookieToken == requestedToken;
            return true;
        }

        public async Task<string> ConvertViewToString(ControllerContext controllerContext, PartialViewResult pvr, string controllerName)
        {
            try
            {
                using (StringWriter writer = new StringWriter())
                {
                    ViewEngineResult vResult = viewEngineData.GetView(pvr.ViewName, pvr.ViewName, false);
                    ViewContext viewContext = new ViewContext(controllerContext, vResult.View, pvr.ViewData, pvr.TempData, writer, new HtmlHelperOptions());
                    await vResult.View.RenderAsync(viewContext);
                    return writer.GetStringBuilder().ToString();
                }
            }
            catch (Exception ex)
            {
                logData.From = "BaseController :: ConvertViewToString";
                logData.InputData = controllerName;
                logData.LogFor = LogType.Error;
                logData.IsSendEmail = true;
                logData.WriteErrorLog(ex, true);
            }

            return "";
        }
        #endregion

        #region Cookie related methods
        [NonAction]
        public void SetCookie(string keyName, string value, HttpResponse responseObject)
        {
            CookieOptions optionData = new CookieOptions();
            optionData.Path = "/";
            optionData.Expires = DateTime.Now.AddMonths(1);
            optionData.HttpOnly = false;
            optionData.IsEssential = true;
            responseObject.Cookies.Append(keyName, EncryptionInfo.EncryptData(value, jwtData, false), optionData);
        }

        public string GetCookie(string keyName, HttpRequest request)
        {
            string cookieValue = "";
            if (request.Cookies != null && request.Cookies[keyName] != "")
            {
                cookieValue = Conversion.ToString(request.Cookies[keyName]);
                cookieValue = EncryptionInfo.DecryptData(cookieValue, jwtData, false);
            }
            return cookieValue;
        }

        public void SetCookieObject(string keyName, object value, HttpResponse responseObject)
        {
            CookieOptions optionData = new CookieOptions();
            optionData.Path = "/";
            optionData.Expires = DateTime.Now.AddMonths(1);
            optionData.HttpOnly = false;
            optionData.IsEssential = true;

            string serializedValue = EncryptionInfo.EncryptData(JsonConvert.SerializeObject(value), jwtData, false);
            responseObject.Cookies.Append(keyName, serializedValue, optionData);
        }

        public T GetCookieObject<T>(string keyName, HttpRequest request)
        {
            string cookieValue = "";
            if (request.Cookies != null && request.Cookies[keyName] != "")
            {
                cookieValue = Conversion.ToString(request.Cookies[keyName]);
                cookieValue = EncryptionInfo.DecryptData(cookieValue, jwtData, false);
            }

            return JsonConvert.DeserializeObject<T>(cookieValue);
        }

        public void ClearCookieInfo(string keyName, HttpResponse responseObject)
        {
            try
            {
                responseObject.Cookies.Delete(keyName);
            }
            catch (Exception)
            {
                //not require to display anything to void the unnecessary key we are updating. 
            }
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string controller = context.RouteData.Values["controller"]?.ToString();
            string action = context.RouteData.Values["action"]?.ToString();

            // Pages that do NOT require login
            bool isAnonymousAllowed =
                (controller == "Home" &&
                (
                    action == "Index" ||
                    action == "AuthorizeUser" ||
                    action == "ForgotPassword" ||
                    action == "OTPVerification" ||
                    action == "VerifyOTP" ||
                    action == "ResendOTP" ||
                    action == "ResetPassword"
                ));

            if (isAnonymousAllowed)
            {
                base.OnActionExecuting(context);
                return;
            }

            // 🔐 LOGIN CHECK
            if (sessionData == null || sessionData.LoggedUserId <= 0)
            {
              
                context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid session" });
                return;
            }

            base.OnActionExecuting(context);
        }

        #endregion

    }
}