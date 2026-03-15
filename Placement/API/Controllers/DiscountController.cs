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
    public class DiscountController : BaseApiController
    {
        private readonly IConfiguration configData;
        private readonly IDiscountInterface _service;
        private readonly LogInfo logData;

        public DiscountController(IConfiguration config, IWebHostEnvironment envDetail, IOptions<LogInfo> logSetting, IDiscountInterface service)
            : base(config)
        {
            configData = config;
            _service = service;
            logData = logSetting.Value;
        }

        [AllowAnonymous]
        [HttpPost("list")]
        public async Task<IActionResult> GetDiscountList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetDiscountList(inputModel);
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
        public async Task<IActionResult> UpdateDiscount([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                DiscountInfo inputModel = JsonConvert.DeserializeObject<DiscountInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateDiscount(inputModel);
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
                logData.From = "DiscountController :: UpdateDiscount";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteDiscount([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                DiscountInfo inputModel = JsonConvert.DeserializeObject<DiscountInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteDiscount(inputModel);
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
                logData.From = "DiscountController :: DeleteDiscount";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("detail")]
        public async Task<IActionResult> GetDiscountDetail([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                DiscountInfo inputModel = JsonConvert.DeserializeObject<DiscountInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetDiscountDetail(inputModel);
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
                logData.From = "DiscountController :: GetDiscountDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }

        [AllowAnonymous]
        [HttpGet("getproductslist")]
        public async Task<IActionResult> GetProductsList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                DiscountForProductsInfo inputModel = JsonConvert.DeserializeObject<DiscountForProductsInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetProductsList(inputModel);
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
