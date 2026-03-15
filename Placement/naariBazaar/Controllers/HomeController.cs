using Core.Entities;
using Core.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ContentModel;
using naariBazaar.Constants;
using naariBazaar.Filters;
using naariBazaar.Helper;
using naariBazaar.Models;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Security.Policy;
using System.Text;

namespace naariBazaar.Controllers
{

    [IgnoreAntiforgeryToken]
    [Route("")]
    public class HomeController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        private string cookieToken;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public HomeController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
            GlobalData globalInfo, IOptions<JwtSetting> jwtConfig, IOptions<LogInfo> logSetting,
            ICompositeViewEngine viewEngineConfig)
            : base(configuration, httpClient, viewEngineConfig, logSetting, jwtConfig, sessionManager)
        {
            _configuration = configuration;
            globalValue = globalInfo;
            _jwtConfig = jwtConfig.Value;
            sessionData = sessionManager;
        }


        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        [HttpGet]
        [Route("login")]
        [Route("")]
        public async Task<IActionResult> Index()
        {

            return View();
        }
        [HttpGet]
        [Route("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            UserInfo data = new UserInfo();

            ResultInfo result = new ResultInfo();
            var inputData = new
            {
                UserId = sessionData.LoggedUserId
            };
            #region Getting DASHBOARD Detail
            result = await CallAPI(ApiInfo.USER_DASHBOARD, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<UserInfo>(result.Data.ToString());

                    }

                }
                catch (Exception ex)
                {
                    result.Status = ResultStatus.Exception;
                }
            return View(data);
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("/authenticate")]
        public async Task<IActionResult> AuthorizeUser([FromBody] UserModel model)
        {
            ResultInfo result = await CallAPI(ApiInfo.USER_AUTHENTICATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);

            if (result.StatusCode == HttpStatusCode.ServiceUnavailable ||
                result.StatusCode == HttpStatusCode.RequestTimeout)
            {
                return Json(new
                {
                    Status = ResultStatus.Error,
                    Message = "No Internet Connection"
                });
            }

            if (result.Status == ResultStatus.Success)
            {
                JObject resultData = JObject.Parse(result.Data.ToString());
                UserModel userData = new UserModel();

                foreach (KeyValuePair<string, JToken> property in resultData)
                {
                    switch (property.Key)
                    {
                        case "userId":
                            userData.UserId = Conversion.ToBigInt(property.Value.ToString());
                            sessionData.LoggedUserId = Conversion.ToBigInt(property.Value.ToString());
                            break;
                        case "email":
                            userData.Email = Conversion.ToString(property.Value.ToString());
                            break;
                        case "displayName":
                            userData.DisplayName = Conversion.ToString(property.Value.ToString());
                            sessionData.DisplayName = Conversion.ToString(property.Value.ToString());
                            break;
                        case "roleName":
                            userData.RoleName = Conversion.ToString(property.Value.ToString());
                            sessionData.RoleName = Conversion.ToString(property.Value.ToString());
                            break;
                        case "isAdmin":
                            userData.IsAdmin = Conversion.ToBool(property.Value.ToString());
                            sessionData.IsAdmin = Conversion.ToBool(property.Value.ToString());
                            break;
                        case "profilePic":
                            userData.ProfilePic = Conversion.ToString(property.Value.ToString());
                            sessionData.ProfilePic = Conversion.ToString(property.Value.ToString());
                            break;
                               case "notificationCount":
                            userData.NotificationCount = Conversion.ToInteger(property.Value.ToString());
                            sessionData.NotificationCount = Conversion.ToInteger(property.Value.ToString());
                            break;
                        case "permissionList":
                            userData.PermissionList = property.Value.Type == JTokenType.Null
                                ? "[]"
                                : property.Value.ToString();

                            sessionData.PermissionList = userData.PermissionList;
                            break;
                        default:
                            break;
                    }
                }

                globalValue.LoggedUserData = userData;
                result.Data = userData;
            }

            return Json(result);
        }

        [Route("logout")]
        public async Task<IActionResult> logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
        [AllowAnonymous]
        [Route("forgotPassword")]
        [HttpGet]
        public async Task<IActionResult> ForgotPassword()
        {

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("/sendotp")]
        public async Task<IActionResult> ForgotPassword([FromBody] UserInfo model)
        {

            ResultInfo result = new ResultInfo();
            UserModel userData = new UserModel();
            result = await CallAPI(ApiInfo.USER_SENDOTP, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (result.Status == ResultStatus.Success)
            {
                TempData["ForgotPasswordEmail"] = model.Email;
            }

            return Json(result);
        }
        [AllowAnonymous]
        [Route("otpVerification")]
        [HttpGet]
        public async Task<IActionResult> OTPVerification()
        {
            if (TempData["ForgotPasswordEmail"] != null)

            {
                ViewBag.Email = TempData["ForgotPasswordEmail"];
                TempData.Keep("ForgotPasswordEmail");
            }
            else
            {
                ViewBag.Email = "Email not found";
            }


            return View();

        }

        [AllowAnonymous]
        [Route("resetPassword")]
        [HttpGet]
        public async Task<IActionResult> ResetPassword()
        {
            if (TempData["ForgotPasswordEmail"] != null)
            {
                ViewBag.Email = TempData["ForgotPasswordEmail"];
                TempData.Keep("ForgotPasswordEmail");
            }
            else
            {
                ViewBag.Email = "Email not found";
            }

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("/verifyotp")]
        public async Task<IActionResult> VerifyOTP([FromBody] UserInfo model)
        {

            ResultInfo result = new ResultInfo();
            UserModel userData = new UserModel();
            result = await CallAPI(ApiInfo.USER_VERIFYOTP, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("/resendotp")]
        public async Task<IActionResult> ResendOTP([FromBody] UserInfo model)
        {

            ResultInfo result = new ResultInfo();
            UserModel userData = new UserModel();
            result = await CallAPI(ApiInfo.USER_RESENDOTP, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("/resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] UserInfo model)
        {

            ResultInfo result = new ResultInfo();
            UserModel userData = new UserModel();
            result = await CallAPI(ApiInfo.USER_RESETPASSWORD, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [HasPermission("users")]
        [Route("customer/list")]
        public async Task<IActionResult> Customer()
        {
            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10);

            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<OrderInfo>>(result.Data.ToString());
                data.PageNo = 1;
                data.TotalCount = result.TotalCount;
                data.PageSize = 10;
            }

            return View(data);
        }

        public async Task<ResultInfo> GetList(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize)
        {
            var inputData = new
            {
                Token = string.IsNullOrEmpty(token) ? "" : token,
                SearchKey = string.IsNullOrEmpty(searchKey) ? "" : searchKey,
                SortBy = string.IsNullOrEmpty(sortBy) ? "" : sortBy,
                SortOrder = string.IsNullOrEmpty(sortOrder) ? "" : sortOrder,
                Filter = string.IsNullOrEmpty(filter) ? "" : filter,
                PageNo = pageNo ?? 1,
                PageSize = pageSize ?? 10,
                UserId = sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_CUSTOMER_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return result;
        }

        [HttpGet]
        [Route("/customer/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize)
        {
            FilterParamInfo pageModel = new FilterParamInfo();
            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<OrderInfo>>(result.Data.ToString());
            }
            var partialViewResult = PartialView("~/Views/Home/_List.cshtml", pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "HomeController_GetListPage");
            return Json(result);
        }
    }
}
