using Core.Entities;
using Core.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace API.Middleware
{
    public class ApiRequestMiddleware
    {
        #region Initialization
        private readonly RequestDelegate request;
        private readonly IConfiguration configData;
        private readonly LogInfo logData;

        public ApiRequestMiddleware(RequestDelegate requestDelegate, IConfiguration configuration,
            IOptions<LogInfo> logSetting, IWebHostEnvironment envDetail)
        {
            request = requestDelegate;
            configData = configuration;
            logData = logSetting.Value;
            logData.FilePath = envDetail.ContentRootPath + logData.FilePath;
        }

        public async Task Invoke(HttpContext context)
        {
            StringBuilder clientRequestDetails = new StringBuilder();
            clientRequestDetails.AppendFormat("\r\nIP Address: {0}", context.Connection.RemoteIpAddress);

            if (IsAuthorizeCall(context))
            {
                MemoryStream requestData = new MemoryStream();
                context.Request.EnableBuffering();

                using (var reader = new StreamReader(context.Request.Body, encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false))
                {
                    var bodyString = await reader.ReadToEndAsync();
                    clientRequestDetails.AppendFormat("JSON Data: {0}", bodyString);

                    logData.From = context.Request.Path;
                    logData.LogFor = LogType.API;
                    logData.InputData = clientRequestDetails.ToString();
                    logData.Message = "Input request";
                    logData.WriteErrorLog(null,false);

                    var bytesToWrite = Encoding.UTF8.GetBytes(bodyString);
                    requestData.Write(bytesToWrite, 0, bytesToWrite.Length);
                    requestData.Seek(0, SeekOrigin.Begin);
                    context.Request.Body = requestData;
                }

                await request(context);
            }
            else
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                ResultInfo errorResponse = new ResultInfo();
                errorResponse.Status = ResultStatus.Error;
                errorResponse.StatusCode = HttpStatusCode.Unauthorized;
                errorResponse.DisplayMessage = "You are not authorized person to access this API";
                errorResponse.Message = "Unauthorized";
                await context.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
            }
        }

        protected bool IsAuthorizeCall(HttpContext context)
        {
            bool isValid = false;
            string authToken = "";
            if (context.Request.Headers.ContainsKey("Authorization"))
            {
                authToken = Convert.ToString(context.Request.Headers["Authorization"]).Replace("Bearer ", "");
            }

            if (authToken != "")
            {
                //isValid = EncryptionInfo.IsValidToken(authToken, false);
                isValid = true;
            }

            return isValid;
        }
        #endregion
    }
}
