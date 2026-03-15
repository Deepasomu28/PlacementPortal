using Core.Entities;
using Core.Models;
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
using System.Drawing;
using System.Net;
using System.Reflection;
using System.Security.Policy;
using System.Text;

namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("discounts")]
    public class DiscountController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        private string cookieToken;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public DiscountController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
            GlobalData globalInfo, IOptions<JwtSetting> jwtConfig, IOptions<LogInfo> logSetting,
            ICompositeViewEngine viewEngineConfig)
            : base(configuration, httpClient, viewEngineConfig, logSetting, jwtConfig, sessionManager)
        {
            _configuration = configuration;
            globalValue = globalInfo;
            _jwtConfig = jwtConfig.Value;
            sessionData = sessionManager;
        }

        [HttpGet]
        [Route("/discount/list")]
        public async Task<IActionResult> Index()
        {

            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10,"{}");


            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<DiscountInfo>>(result.Data.ToString());
                data.PageNo = 1;
                data.TotalCount = result.TotalCount;
                data.PageSize = 10;

            }

            return View(data);
        }
        public async Task<ResultInfo> GetList(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {

            var inputData = new
            {
                Token = string.IsNullOrEmpty(token) ? "" : token,
                SearchKey = string.IsNullOrEmpty(searchKey) ? "" : searchKey,
                SortBy = string.IsNullOrEmpty(sortBy) ? "" : sortBy,
                SortOrder = string.IsNullOrEmpty(sortOrder) ? "" : sortOrder,
                Filter = string.IsNullOrEmpty(filter) ? "" : filter,
                PageNo = pageNo.HasValue ? pageNo.Value : 1,
                PageSize = pageSize.HasValue ? pageSize.Value : 10,
                type = type,
                UserId = sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_DISCOUNT_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);

            return result;

        }

        [HttpGet]
        [Route("/discount/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            List<DiscountInfo> data = new List<DiscountInfo>();

            FilterParamInfo pageModel = new FilterParamInfo();


            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize,type);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<DiscountInfo>>(result.Data.ToString());
            }
            PartialViewResult partialViewResult;
            string viewName = "~/Views/Discount/_List.cshtml";
            partialViewResult = PartialView(viewName, pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "DiscountController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/discount/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] DiscountInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.DISCOUNT_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("discount/delete")]
        public async Task<IActionResult> Delete([FromBody] DiscountInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.DISCOUNT_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }
        [HttpGet]
        [Route("/discount/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            DiscountInfo data = new DiscountInfo();

            ResultInfo result = new ResultInfo();
            if (id > 0)
            {
                data.Id = id;
                var inputRequest = new
                {
                    Id = id,
                    UserId = sessionData.LoggedUserId

                };

                #region Getting Event Detail
                result = await CallAPI(ApiInfo.GET_DISCOUNT_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<DiscountInfo>(result.Data.ToString());

                    }

                }
                catch (Exception ex)
                {
                    result.Status = ResultStatus.Exception;
                }
            }
            else
            {
                data.Id = 0;
            }
            return View(data);
        }

        [HttpGet]
        [Route("discount/getproductslist")]
        public async Task<ResultInfo> GetProductsList(string DosageForm)
        {
            var inputRequest = new
            {
                DosageForm = DosageForm,
                UserId = sessionData.LoggedUserId

            };
            ResultInfo result = await CallAPI(ApiInfo.GET_PRODUCTSLIST, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

            if (result.Status == ResultStatus.Success && result.Data != null)
            {
                var products = JsonConvert.DeserializeObject<List<DiscountForProductsInfo>>(result.Data.ToString());
                result.Data = products;   
            }

            return result; 
        }

        [HttpGet]
        [Route("discount/getpharmacylist")]
        public async Task<ResultInfo> GetPharmacyList()
        {   
            var inputRequest = new
            {
                AgencyId = sessionData.LoggedUserId,

            };
            ResultInfo result = await CallAPI(ApiInfo.GET_PHARMACYLIST, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Post);

            if (result.Status == ResultStatus.Success && result.Data != null)
            {
                var Pharmacy = JsonConvert.DeserializeObject<List<PharmacyInfo>>(result.Data.ToString());
                result.Data = Pharmacy;
            }

            return result;
        }

        [HttpGet]
        [Route("/discount/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            DiscountInfo data = new DiscountInfo();

            ResultInfo result = new ResultInfo();
            if (id > 0)
            {
                data.Id = id;
                var inputRequest = new
                {
                    Id = id,
                    UserId = sessionData.LoggedUserId

                };

                #region Getting Event Detail
                result = await CallAPI(ApiInfo.GET_DISCOUNT_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<DiscountInfo>(result.Data.ToString());

                    }

                }
                catch (Exception ex)
                {
                    result.Status = ResultStatus.Exception;
                }
            }
            else
            {
                data.Id = 0;
            }
            return View(data);
        }
    }
}
