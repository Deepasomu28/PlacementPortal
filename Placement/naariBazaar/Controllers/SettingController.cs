using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Policy;
using NuGet.ContentModel;
using System.Drawing;
using System.Net;
using System.Text;
using System.Reflection;
using naariBazaar.Helper;
using naariBazaar.Models;
using naariBazaar.Constants;
using Microsoft.AspNetCore.Mvc.Rendering;
using naariBazaar.Filters;
namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("settings")]
    public class SettingController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        private string cookieToken;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }
        private readonly string wwwFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        public SettingController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
            GlobalData globalInfo, IOptions<JwtSetting> jwtConfig, IOptions<LogInfo> logSetting,
            ICompositeViewEngine viewEngineConfig)
            : base(configuration, httpClient, viewEngineConfig, logSetting, jwtConfig, sessionManager)
        {
            _configuration = configuration;
            globalValue = globalInfo;
            _jwtConfig = jwtConfig.Value;
            sessionData = sessionManager;
        }

        [HttpPost]
        [Route("/setting/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] SettingInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.SETTING_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

       

        [HttpGet]
        [Route("/settings")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            SettingInfo data = new SettingInfo();

            ResultInfo result = new ResultInfo();
            var inputParam = new
            {
                UserId = sessionData.LoggedUserId
            };
            result = await CallAPI(ApiInfo.GET_SETTING_DETAILBYID, inputParam, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
            if (result.Status == ResultStatus.Success)
            {
                data = JsonConvert.DeserializeObject<SettingInfo>(result.Data.ToString());
                id = data.Id;
            }
            else
            {
                data.Id = 0;
            }
            if (id > 0)
            {
                data.Id = id;
                var inputRequest = new
                {
                    Id = id,
                    UserId = sessionData.LoggedUserId
                };

                result = await CallAPI(ApiInfo.GET_SETTING_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<SettingInfo>(result.Data.ToString());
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
            ViewBag.IsAdmin = sessionData.IsAdmin;
            return View(data);
        }

    }
}
