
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
    public class ReportController : BaseApiController
    {
        private readonly IConfiguration configData;
        private readonly IReportInterface _service;
        private readonly LogInfo logData;

        public ReportController(IConfiguration config, IWebHostEnvironment envDetail, IOptions<LogInfo> logSetting, IReportInterface service)
            : base(config)
        {
            configData = config;
            _service = service;
            logData = logSetting.Value;
        }
        [AllowAnonymous]
        [HttpPost("generatereport")]
        public async Task<IActionResult> GenerateReport([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                ReportInfo inputModel = JsonConvert.DeserializeObject<ReportInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GenerateReport(inputModel);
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

    }
}
