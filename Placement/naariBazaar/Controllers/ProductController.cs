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
    [HasPermission("products")]
    public class ProductController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        private string cookieToken;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public ProductController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("/product/list")]
        public async Task<IActionResult> Index()
        {

            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10,"{}");


            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<ProductInfo>>(result.Data.ToString());
                data.PageNo = 1;
                data.TotalCount = result.TotalCount;
                data.PageSize = 10;

            }

            var inputData = new ProductInfo
            {
                UserId = sessionData.LoggedUserId
            };

            var productResult = await CallAPI(ApiInfo.FETCH_ALLPRODUCT, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (productResult.Status == ResultStatus.Success && productResult.Data != inputData)
            {
                data.ProductList = JsonConvert.DeserializeObject<List<ProductInfo>>(productResult.Data.ToString());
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

            ResultInfo result = await CallAPI(ApiInfo.GET_PRODUCT_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);

            return result;

        }

        [HttpGet]
        [Route("/product/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            List<ProductInfo> data = new List<ProductInfo>();

            FilterParamInfo pageModel = new FilterParamInfo();


            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize, type);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<ProductInfo>>(result.Data.ToString());
            }
            PartialViewResult partialViewResult;
            string viewName = "~/Views/Product/_List.cshtml";
            partialViewResult = PartialView(viewName, pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "ProductController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/product/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] ProductInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.PRODUCT_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("product/delete")]
        public async Task<IActionResult> Delete([FromBody] ProductInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.PRODUCT_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }
        [HttpGet]
        [Route("/product/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            ProductInfo data = new ProductInfo();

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
                result = await CallAPI(ApiInfo.GET_PRODUCT_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<ProductInfo>(result.Data.ToString());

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
        [Route("/product/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            ProductInfo data = new ProductInfo();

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
                result = await CallAPI(ApiInfo.GET_PRODUCT_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<ProductInfo>(result.Data.ToString());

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
