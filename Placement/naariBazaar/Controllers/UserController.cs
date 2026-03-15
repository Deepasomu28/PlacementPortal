using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Constants;
using naariBazaar.Helper;
using naariBazaar.Models;
using System.Text.RegularExpressions;
using naariBazaar.Filters;
namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("users")]
    public class UserController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }

        public UserController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("/user/list")]
        public async Task<IActionResult> Index()
        {
            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10,"{}");

            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<UserInfo>>(result.Data.ToString());
                data.PageNo = 1;
                data.TotalCount = result.TotalCount;
                data.PageSize = 10;
            }
            var inputData = new RoleInfo
            {
                UserId = sessionData.LoggedUserId
            };
            var roleResult = await CallAPI(ApiInfo.GET_ALLROLES, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (roleResult.Status == ResultStatus.Success && roleResult.Data != inputData)
            {
                data.RoleList = JsonConvert.DeserializeObject<List<RoleInfo>>(roleResult.Data.ToString());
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

            ResultInfo result = await CallAPI(ApiInfo.GET_USER_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return result;
        }

        [HttpGet]
        [Route("/user/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            FilterParamInfo pageModel = new FilterParamInfo();
            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize, type);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<UserInfo>>(result.Data.ToString());
            }
            var partialViewResult = PartialView("~/Views/User/_List.cshtml", pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "UserController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/user/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] UserInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.USER_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("user/delete")]
        public async Task<IActionResult> Delete([FromBody] UserInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.USER_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [Route("/user/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            UserInfo data = new UserInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_USER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<UserInfo>(result.Data.ToString());
                    if (!string.IsNullOrEmpty(data.ProfilePic))
                    {
                        string cleanJson = Regex.Replace(data.ProfilePic, @"[^\u0000-\u007F]+", "");

                        try
                        {
                            data.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(cleanJson);
                        }
                        catch (JsonReaderException ex)
                        {
                           
                        }
                    }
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
            var roleResult = await CallAPI(ApiInfo.GET_ALLROLES, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (roleResult.Status == ResultStatus.Success && roleResult.Data != inputData)
            {
                data.RoleList = JsonConvert.DeserializeObject<List<RoleInfo>>(roleResult.Data.ToString());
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
        [Route("/user/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            UserInfo data = new UserInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_USER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<UserInfo>(result.Data.ToString());
                    if (!string.IsNullOrEmpty(data.ProfilePic))
                    {
                        string cleanJson = Regex.Replace(data.ProfilePic, @"[^\u0000-\u007F]+", "");

                        try
                        {
                            data.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(cleanJson);
                        }
                        catch (JsonReaderException ex)
                        {

                        }
                    }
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
