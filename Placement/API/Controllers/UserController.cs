using Amazon.S3.Model;
using Amazon.S3;
using Amazon;
using API.Filters;
using Core.Entities;
using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Reflection;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController
    {
        private readonly IConfiguration configData;
        private readonly IUserInterface _service;
        private readonly LogInfo logData;

        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public UserController(IConfiguration config, IWebHostEnvironment envDetail, IOptions<LogInfo> logSetting, IUserInterface service)
            : base(config)
        {
            configData = config;
            _service = service;
            logData = logSetting.Value;
        }
        [AllowAnonymous]
        [HttpPost("authenticate")]
        public async Task<IActionResult> AuthenticateUser([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.AuthenticateUser(inputModel);
                if (resultResponse.Status == ResultStatus.Success && resultResponse.Data is UserInfo response)
                {
                        object resultData;

                        if (string.Equals(response.LoginType, "pharmacy", StringComparison.OrdinalIgnoreCase))
                        {
                            resultData = new
                            {
                                userId = response.Id,
                                displayName = response.DisplayName,
                                email = response.Email,
                                logintype = response.LoginType
                            };
                        }
                        else
                        {
                            resultData = new
                            {
                                userId = response.Id,
                                displayName = response.DisplayName,
                                email = response.Email,
                                logintype = response.LoginType,
                                isAdmin = response.IsAdmin,
                                roleName = response.RoleName,
                                profilePic = response.ProfilePic,
                                notificationCount = response.UnreadNotificationCount,
                                permissionList = JsonConvert.DeserializeObject(response.PermissionList)
                            };
                        }
                        resultResponse.Data = resultData;
                        resultResponse.DisplayMessage = "Success";
                        resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);
        }
        [AllowAnonymous]
        [HttpPost("sendotp")]
        public async Task<IActionResult> SendOTP([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.SendOTP(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;

                    if (resultResponse.emailTemplateList.Count > 0)
                    {
                        EmailTemplateBuilder builder = new EmailTemplateBuilder();
                        builder.logData = logData;
                        builder.Data = resultResponse.EmailData.KeyData;
                        SendEmail(builder, resultResponse.EmailData.KeyData, resultResponse.EmailData);
                    }
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("verifyotp")]
        public async Task<IActionResult> VerifyOTP([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.VerifyOTP(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("resendotp")]
        public async Task<IActionResult> ResendOTP([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.ResendOTP(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;

                    if (resultResponse.emailTemplateList.Count > 0)
                    {
                        EmailTemplateBuilder builder = new EmailTemplateBuilder();
                        builder.logData = logData;
                        builder.Data = resultResponse.EmailData.KeyData;
                        SendEmail(builder, resultResponse.EmailData.KeyData, resultResponse.EmailData);
                    }
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.ResetPassword(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);
        }
        [AllowAnonymous]
        [HttpPost("getdashboarddata")]
        public async Task<IActionResult> GetDashboardData([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);
                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetDashboardData(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("getallproducts")]
        public async Task<IActionResult> GetAllProducts([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAllProducts(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("getallsupplier")]
        public async Task<IActionResult> GetAllSupplier([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                SupplierInfo inputModel = JsonConvert.DeserializeObject<SupplierInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAllSupplier(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("getallmodules")]
        public async Task<IActionResult> GetAllModules()
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                ModuleInfo inputModel = new ModuleInfo();

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAllModules(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("list")]
        public async Task<IActionResult> GetUserList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetUserList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateUser([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateUser(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateUser";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteUser([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteUser(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: DeleteUser";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("detail")]
        public async Task<IActionResult> GetUserDetail([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                UserInfo inputModel = JsonConvert.DeserializeObject<UserInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetUserDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetUserDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("signup")]
        public async Task<IActionResult> UpdatePharmacy([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                // Upload Drug License 
                if (inputModel.DrugLicenseData != null && IsValidBase64(inputModel.DrugLicenseData.Base64))
                {
                    inputModel.DrugLicenseData = await UploadToS3(inputModel.DrugLicenseData);
                }

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdatePharmacy(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdatePharmacy";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("agencylist")]
        public async Task<IActionResult> GetAgencyList([FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //AgencyInfo inputModel = JsonConvert.DeserializeObject<AgencyInfo>(inputjsonData);

                AgencyInfo inputModel = new AgencyInfo
                {
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAgencyList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetAgencyList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpGet("agencydetail")]
        public async Task<IActionResult> GetAgencyDetail([FromQuery] Int64 Id, [FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //AgencyInfo inputModel = JsonConvert.DeserializeObject<AgencyInfo>(inputjsonData);

                AgencyInfo inputModel = new AgencyInfo
                {
                    Id = Id,
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAgencyDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetAgencyDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpGet("productdetail")]
        public async Task<IActionResult> ProductDetail([FromQuery] Int64 PharmacyId, [FromQuery] Int64 AgencyId, [FromQuery] int ProductId)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);

                ProductInfo inputModel = new ProductInfo
                {
                    PharmacyId = PharmacyId,
                    AgencyId = AgencyId,
                    ProductId = ProductId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.ProductDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: ProductDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("joinagency")]
        public async Task<IActionResult> JoinAgency([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                AgencyInfo inputModel = JsonConvert.DeserializeObject<AgencyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.JoinAgency(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: JoinAgency";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("leaveagency")]
        public async Task<IActionResult> LeaveAgency([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                AgencyInfo inputModel = JsonConvert.DeserializeObject<AgencyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.LeaveAgency(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: LeaveAgency";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("ordercartlist")]
        public async Task<IActionResult> GetOrderCartList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetOrderCartList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("updateordercart")]
        public async Task<IActionResult> UpdateOrderCart([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                OrderCartInfo inputModel = JsonConvert.DeserializeObject<OrderCartInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateOrderCart(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateOrderCart";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("myorderlist")]
        public async Task<IActionResult> GetMyOrdersList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetMyOrdersList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("deletemyorder")]
        public async Task<IActionResult> DeleteMyOrder([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                MyOrdersInfo inputModel = JsonConvert.DeserializeObject<MyOrdersInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteMyOrder(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: DeleteMyOrder";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("myorderdetail")]
        public async Task<IActionResult> GetMyOrderDetail([FromQuery] Int64 OrderId, [FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //MyOrdersInfo inputModel = JsonConvert.DeserializeObject<MyOrdersInfo>(inputjsonData);

                MyOrdersInfo inputModel = new MyOrdersInfo
                {
                    OrderId = OrderId,
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetMyOrderDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetMyOrderDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }
        [AllowAnonymous]
        [HttpPost("getcustomer")]
        public async Task<IActionResult> GetCustomerList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetCustomerList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("fetchallproducts")]
        public async Task<IActionResult> FetchAllProducts([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.FetchAllProducts(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("updatewishlist")]
        public async Task<IActionResult> UpdateWishList([FromBody] string inputjsonData)
            {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                WishListInfo inputModel = JsonConvert.DeserializeObject<WishListInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateWishList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateWishList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("deletewishlist")]
        public async Task<IActionResult> DeleteWishList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                WishListInfo inputModel = JsonConvert.DeserializeObject<WishListInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteWishList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: DeleteWishList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpGet("getwishlist")]
        public async Task<IActionResult> GetWishList([FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //WishListInfo inputModel = JsonConvert.DeserializeObject<WishListInfo>(inputjsonData);

                WishListInfo inputModel = new WishListInfo
                {
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetWishList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetWishList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpGet("getprofiledetail")]
        public async Task<IActionResult> GetProfileDetail([FromQuery] Int64 Id, [FromQuery] string LoginType)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                PharmacyInfo inputModel = new PharmacyInfo
                {
                    Id = Id,
                    LoginType = LoginType,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetProfileDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetProfileDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("updateprofile")]
        public async Task<IActionResult> UpdateProfile([FromBody] string inputjsonData )
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                // Upload Logo ONLY if base64 exists
                if (inputModel.LogoData != null && IsValidBase64(inputModel.LogoData.Base64))
                {
                    inputModel.LogoData = await UploadToS3(inputModel.LogoData);
                }

                // Upload Drug License ONLY if base64 exists
                if (inputModel.DrugLicenseData != null && IsValidBase64(inputModel.DrugLicenseData.Base64))
                {
                    inputModel.DrugLicenseData = await UploadToS3(inputModel.DrugLicenseData);
                }

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateProfile(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateProfile";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.ChangePassword(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: ChangePassword";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("deleteaccount")]
        public async Task<IActionResult> DeleteAccount([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteAccount(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: DeleteAccount";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("agencydashboard")]
        public async Task<IActionResult> GetAgencyDashboard([FromQuery] Int64 AgencyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //AgencyDashboardInfo inputModel = JsonConvert.DeserializeObject<AgencyDashboardInfo>(inputjsonData);
                AgencyDashboardInfo inputModel = new AgencyDashboardInfo
                {
                    AgencyId = AgencyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAgencyDashboard(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetAgencyDashboard";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

      

        [AllowAnonymous]
        [HttpGet("getpharmacylist")]
        public async Task<IActionResult> GetPharmacyList([FromQuery] Int64 AgencyId, [FromQuery] string Type)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);
                PharmacyInfo inputModel = new PharmacyInfo
                {
                    AgencyId = AgencyId,
                    Type = Type,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetPharmacyList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetPharmacyList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpGet("getaddresslist")]
        public async Task<IActionResult> GetAddressList([FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);
                PharmacyInfo inputModel = new PharmacyInfo
                {
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAddressList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetAddressList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("updateaddress")]
        public async Task<IActionResult> UpdateAddress([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateAddress(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateAddress";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("deleteaddress")]
        public async Task<IActionResult> DeleteAddress([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteAddress(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: DeleteAddress";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("setdefaultaddress")]
        public async Task<IActionResult> SetDefaultAddress([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.SetDefaultAddress(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: SetDefaultAddress";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("pharmacyorderslist")]
        public async Task<IActionResult> GetPharmacyOrdersList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetPharmacyOrdersList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }
       
        [AllowAnonymous]
        [HttpGet("pharmacyorderdetail")]
        public async Task<IActionResult> GetPharmacyOrderDetail([FromQuery] Int64 OrderId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //MyOrdersInfo inputModel = JsonConvert.DeserializeObject<MyOrdersInfo>(inputjsonData);

                MyOrdersInfo inputModel = new MyOrdersInfo
                {
                    OrderId = OrderId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetPharmacyOrderDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetPharmacyOrderDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("productcategorylist")]
        public async Task<IActionResult> GetProductCategoryList([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);
                
                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetProductCategoryList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetProductCategoryList";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("updateproductstatus")]
        public async Task<IActionResult> UpdateProductStatus([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateProductStatus(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateProductStatus";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("pharmacydashboard")]
        public async Task<IActionResult> GetPharmacyDashboard([FromQuery] Int64 PharmacyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                //PharmacyDashboardInfo inputModel = JsonConvert.DeserializeObject<PharmacyDashboardInfo>(inputjsonData);
                PharmacyDashboardInfo inputModel = new PharmacyDashboardInfo
                {
                    PharmacyId = PharmacyId,
                    AuthToken = GetAuthToken(HttpContext)
                };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetPharmacyDashboard(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetPharmacyDashboard";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }
        [AllowAnonymous]
        [HttpPost("myordercheckoutdetail")]
        public async Task<IActionResult> GetcheckoutDetail([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                OrderCartInfo inputModel = JsonConvert.DeserializeObject<OrderCartInfo>(inputjsonData);

                
                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetcheckoutDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetcheckoutDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }


        [AllowAnonymous]
        [HttpPost("updateproductreview")]
        public async Task<IActionResult> UpdateProductReview([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ProductReviewInfo inputModel = JsonConvert.DeserializeObject<ProductReviewInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateProductReview(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateProductReview";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("updatepharmacyrequest")]
        public async Task<IActionResult> UpdatePharmacyRequest([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                AgencyInfo inputModel = JsonConvert.DeserializeObject<AgencyInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdatePharmacyRequest(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdatePharmacyRequest";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("agencyproductlist")]
        public async Task<IActionResult> GetAgencyProductList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAgencyProductList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("agencyproductdetail")]
        public async Task<IActionResult> GetAgencyProductDetail([FromQuery] Int64 Id, Int64 AgencyId)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                 //inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                 //ProductInfo inputModel = JsonConvert.DeserializeObject<ProductInfo>(inputjsonData);
                 ProductInfo inputModel = new ProductInfo
                 {
                     Id = Id,
                     AgencyId = AgencyId,
                     AuthToken = GetAuthToken(HttpContext)
                 };
                //inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAgencyProductDetail(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: GetAgencyProductDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpPost("updateorderstatus")]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                MyOrdersInfo inputModel = JsonConvert.DeserializeObject<MyOrdersInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateOrderStatus(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateOrderStatus";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("updatenotificationreadstatus")]
        public async Task<IActionResult> UpdateNotificationReadStatus([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                NotificationInfo inputModel = JsonConvert.DeserializeObject<NotificationInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateNotificationReadStatus(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                logData.From = "UserController :: UpdateNotificationReadStatus";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }
        [AllowAnonymous]
        [HttpPost("notificationlist")]
        public async Task<IActionResult> NotificationList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.NotificationList(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;

            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("getallpharmacy")]
        public async Task<IActionResult> GetAllPharmacy([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                PharmacyInfo inputModel = JsonConvert.DeserializeObject<PharmacyInfo>(inputjsonData);
                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetAllPharmacy(inputModel);
                if (resultResponse.Status == ResultStatus.Success)
                {
                    resultResponse.Status = ResultStatus.Success;
                    resultResponse.DisplayMessage = "Success";
                    resultResponse.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    resultResponse.Status = ResultStatus.Error;

                    resultResponse.DisplayMessage = "Invalid";
                }

            }
            catch (Exception ex)
            {
                resultResponse.Status = ResultStatus.Exception;
                resultResponse.StatusCode = HttpStatusCode.InternalServerError;
            }

            return CreateAPIResponse(resultResponse);

        }
        private async Task<AttachmentInfo> UploadToS3(AttachmentInfo file)
        {
            string bucketName = "frugalnova-images";
            string folderPath = "blue-mormon/images/";
            string awsAccessKey = "AKIATQ7GX5R6TZZYTJQB";
            string awsSecretKey = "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";
            string region = "ap-south-1";

            var s3Client = new AmazonS3Client(awsAccessKey, awsSecretKey, RegionEndpoint.GetBySystemName(region));

            // 1️⃣ Remove base64 prefix
            string base64 = file.Base64.Contains(",")
    ? file.Base64.Split(',')[1]
    : file.Base64;

            // 2️⃣ CLEAN the base64 string
            base64 = base64.Trim()
                           .Replace("\r", "")
                           .Replace("\n", "")
                           .Replace(" ", "");

            // 2️⃣ Convert to bytes
            byte[] fileBytes = Convert.FromBase64String(base64);

            // 3️⃣ Generate unique name
            string extension = Path.GetExtension(file.DisplayFileName);
            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string s3Key = folderPath + uniqueFileName;

            // 4️⃣ Upload to S3
            using var stream = new MemoryStream(fileBytes);
            string contentType = GetContentType(file.DisplayFileName);

            await s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = bucketName,
                Key = s3Key,
                InputStream = stream,
                ContentType = contentType
            });

            // 5️⃣ Return S3 metadata
            return new AttachmentInfo
            {
                DisplayFileName = file.DisplayFileName,
                UniqueFileName = uniqueFileName,
                FileType = extension,
                FileUrl = $"https://{bucketName}.s3.ap-south-1.amazonaws.com/{s3Key}"
            };
        }
        private static string GetContentType(string fileName)
        {
            var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(fileName, out string contentType))
            {
                contentType = "application/octet-stream"; 
            }

            return contentType;
        }
        bool IsValidBase64(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64)) return false;

            // Remove prefix if present
            if (base64.Contains(","))
                base64 = base64.Split(',')[1];

            base64 = base64.Trim()
                           .Replace("\r", "")
                           .Replace("\n", "")
                           .Replace(" ", "");

            try
            {
                Convert.FromBase64String(base64);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }

}