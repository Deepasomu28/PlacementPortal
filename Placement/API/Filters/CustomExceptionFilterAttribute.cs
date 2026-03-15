using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text;

namespace API.Filters
{
    public class CustomExceptionFilterAttribute : Attribute, IExceptionFilter
    {
        private readonly LogInfo logData;

        public CustomExceptionFilterAttribute(IOptions<LogInfo> logSetting,
            IWebHostEnvironment envDetail)
        {
            logData = logSetting.Value;

            if (!logData.FilePath.Contains(envDetail.ContentRootPath))
            {
                logData.FilePath = envDetail.ContentRootPath + "\\" + logData.FilePath;
            }
        }

        public void OnException(ExceptionContext context)
        {
            logData.LogFor = LogType.Error;
            logData.IsSendEmail = true;
            logData.WriteErrorLog(context.Exception,true);

            context.Result = new ViewResult()
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                ViewName = "Error"
            };
            context.ExceptionHandled = true;
        }
    }
}
