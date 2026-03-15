using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Constants;
using naariBazaar.Filters;
using naariBazaar.Helper;
using naariBazaar.Models;

namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("stocks")]
    public class StockController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }

        public StockController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("/stock/list")]
        public async Task<IActionResult> Index()
        {
            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10, "{}");

            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<StockInfo>>(result.Data.ToString());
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
                PageNo = pageNo ?? 1,
                PageSize = pageSize ?? 10,
                type = type,
                UserId = sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_STOCK_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return result;
        }

        [HttpGet]
        [Route("/stock/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            FilterParamInfo pageModel = new FilterParamInfo();
            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize, type);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<StockInfo>>(result.Data.ToString());
            }
            var partialViewResult = PartialView("~/Views/Stock/_List.cshtml", pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "StockController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/stock/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] StockInfo model)
        {
           model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.STOCK_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("stock/delete")]
        public async Task<IActionResult> Delete([FromBody] StockInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.STOCK_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [Route("/stock/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            StockInfo data = new StockInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_STOCK_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<StockInfo>(result.Data.ToString());
               
                }
            }
            else
            {
                data.Id = 0;
            }
            var inputData = new RoleInfo
            {
                UserId = sessionData.LoggedUserId
            };
            var prodResult = await CallAPI(ApiInfo.GET_ALLPRODUCT, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (prodResult.Status == ResultStatus.Success && prodResult.Data != inputData)
            {
                data.ProductList = JsonConvert.DeserializeObject<List<ProductInfo>>(prodResult.Data.ToString());
            }
            var InputData = new SupplierInfo
            {
                UserId = sessionData.LoggedUserId
            };
            // 🔹 Fetch supplier list
            var suppResult = await CallAPI(ApiInfo.GET_ALLSUPPLIER, InputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (suppResult.Status == ResultStatus.Success && suppResult.Data != InputData)
            {
                data.SupplierList = JsonConvert.DeserializeObject<List<SupplierInfo>>(suppResult.Data.ToString());
            }
            return View(data);
        }
        [HttpGet]
        [Route("/stock/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            StockInfo data = new StockInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_STOCK_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<StockInfo>(result.Data.ToString());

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
