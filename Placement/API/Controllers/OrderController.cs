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
    public class OrderController : BaseApiController
    {
        private readonly IConfiguration configData;
        private readonly IOrderInterface _service;
        private readonly LogInfo logData;

        public OrderController(IConfiguration config, IWebHostEnvironment envDetail, IOptions<LogInfo> logSetting, IOrderInterface service)
            : base(config)
        {
            configData = config;
            _service = service;
            logData = logSetting.Value;
        }

        [AllowAnonymous]
        [HttpPost("list")]
        public async Task<IActionResult> GetOrderList([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                FilterParamInfo inputModel = JsonConvert.DeserializeObject<FilterParamInfo>(inputjsonData);

                inputModel.Token = GetAuthToken(HttpContext);
                resultResponse = await _service.GetOrderList(inputModel);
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
        public async Task<IActionResult> UpdateOrder([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                OrderInfo inputModel = JsonConvert.DeserializeObject<OrderInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.UpdateOrder(inputModel);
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
                logData.From = "OrderController :: UpdateOrder";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteOrder([FromBody] string inputjsonData)
        {

            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                OrderInfo inputModel = JsonConvert.DeserializeObject<OrderInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.DeleteOrder(inputModel);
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
                logData.From = "OrderController :: DeleteOrder";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);

        }

        [AllowAnonymous]
        [HttpGet("detail")]
        public async Task<IActionResult> GetOrderDetail([FromBody] string inputjsonData)
        {
            ResultInfo resultResponse = new ResultInfo();
            try
            {
                inputjsonData = EncryptionDecryptionInfo.DecryptString(inputjsonData);
                OrderInfo inputModel = JsonConvert.DeserializeObject<OrderInfo>(inputjsonData);

                inputModel.AuthToken = GetAuthToken(HttpContext);
                resultResponse = await _service.GetOrderDetail(inputModel);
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
                logData.From = "OrderController :: GetOrderDetail";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
            }

            return CreateAPIResponse(resultResponse);
        }
    }
}
