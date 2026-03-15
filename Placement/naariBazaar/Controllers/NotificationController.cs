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
    [HasPermission("notifications")]
    public class NotificationController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        private string cookieToken;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public NotificationController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("/notification/list")]
        public async Task<IActionResult> Index()
        {

            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10);


            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<NotificationInfo>>(result.Data.ToString());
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
                PageNo = pageNo.HasValue ? pageNo.Value : 1,
                PageSize = pageSize.HasValue ? pageSize.Value : 10,
                UserType = "Agency",
                UserId= sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_NOTIFICATION_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);

            return result;

        }

        [HttpGet]
        [Route("/notification/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize)
        {
            List<NotificationInfo> data = new List<NotificationInfo>();

            FilterParamInfo pageModel = new FilterParamInfo();


            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<NotificationInfo>>(result.Data.ToString());
            }
            PartialViewResult partialViewResult;
            string viewName = "~/Views/Notification/_List.cshtml";
            partialViewResult = PartialView(viewName, pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "NotificationController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/notification/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] NotificationInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.NOTIFICATION_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [Route("/notification/notifylist")]
        public async Task<IActionResult> GetNotifyList()
        {
            NotificationInfo model = new NotificationInfo
            {
                UserId = sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_NOTIFY_LIST, model, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

            var notificationData = JsonConvert.DeserializeObject<List<NotificationInfo>>(result.Data.ToString());
            return Json(new { status = result.Status, data = notificationData });
        }
        [HttpPost]
        [Route("/notification/updatenotificationreadstatus")]
        public async Task<IActionResult> UpdateNotificationReadStatus(NotificationInfo model)
        {

            FilterParamInfo data = new FilterParamInfo();
            
            model.UserType = "Agency";
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.NOTIFICATION_READSTATUS, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

    }
}
