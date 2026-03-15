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
    public class SettingController : BaseApiController
    {
        private readonly IConfiguration configData;
        private readonly ISettingInterface _service;
        private readonly LogInfo logData;

        public SettingController(IConfiguration config, IWebHostEnvironment envDetail, IOptions<LogInfo> logSetting, ISettingInterface service)
            : base(config)
        {
            configData = config;
            _service = service;
            logData = logSetting.Value;
        }

        [AllowAnonymous]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateSetting([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                SettingInfo inputModel = JsonConvert.DeserializeObject<SettingInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateSetting(inputModel);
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
                logData.From = "SettingController :: UpdateSetting";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("detail")]
        public async Task<IActionResult> GetSettingDetail([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                SettingInfo inputModel = JsonConvert.DeserializeObject<SettingInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetSettingDetail(inputModel);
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
                logData.From = "SettingController :: GetSettingDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpGet("getsettingsdetail")]
        public async Task<IActionResult> GetSettingDetailById([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {

                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                SettingInfo inputModel = JsonConvert.DeserializeObject<SettingInfo>(inputjsonData);
                
                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetSettingDetailById(inputModel);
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
    }
}