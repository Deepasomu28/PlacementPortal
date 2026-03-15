using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Helper;
using naariBazaar.Models;
using naariBazaar.Constants;
using Microsoft.AspNetCore.Mvc.Rendering;
using naariBazaar.Filters;

namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("suppliers")]
    public class SupplierController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }

        public SupplierController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("/supplier/list")]
        public async Task<IActionResult> Index()
        {
            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10);

            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<SupplierInfo>>(result.Data.ToString());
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

            ResultInfo result = await CallAPI(ApiInfo.GET_SUPPLIER_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return result;
        }

        [HttpGet]
        [Route("/supplier/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize)
        {
            FilterParamInfo pageModel = new FilterParamInfo();
            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<SupplierInfo>>(result.Data.ToString());
            }
            var partialViewResult = PartialView("~/Views/Supplier/_List.cshtml", pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "SupplierController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/supplier/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] SupplierInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.SUPPLIER_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("supplier/delete")]
        public async Task<IActionResult> Delete([FromBody] SupplierInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.SUPPLIER_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [Route("/supplier/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            SupplierInfo data = new SupplierInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_SUPPLIER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<SupplierInfo>(result.Data.ToString());
                }
            }
            else
            {
                data.Id = 0;
            }
            var jsonFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/data/countries.json");
            var countryList = JsonConvert.DeserializeObject<List<CountryInfo>>(System.IO.File.ReadAllText(jsonFile));

            // Country dropdown
            var countries = countryList
                            .OrderBy(c => c.name)
                            .Select(c => new SelectListItem { Value = c.name, Text = c.name })
                            .ToList();
            ViewBag.Countries = countries;

            // Dictionary for dynamic state lookup
            var countryStates = countryList.ToDictionary(c => c.name, c => c.states);
            ViewBag.CountryStates = countryStates;
            return View(data);
        }
        [HttpGet]
        [Route("/supplier/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            SupplierInfo data = new SupplierInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_SUPPLIER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<SupplierInfo>(result.Data.ToString());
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
