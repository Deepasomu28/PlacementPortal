using naariBazaar.Constants;
using naariBazaar.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Core.Models;

namespace naariBazaar.Filters
{
    public class SessionTimeoutFilter : IActionFilter
    {
        public GlobalData globalValue { get; set; }
        private readonly JwtSetting jwtData;
        public SessionTimeoutFilter(GlobalData globalInfo, IOptions<JwtSetting> jwtSetting)
        {
            globalValue = globalInfo;
            jwtData = jwtSetting.Value;

        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("BLUEMORMON_LoggedUserId") == null)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid session" });
            }
            else if(context.HttpContext.Session.GetString("BLUEMORMON_LoggedUserId") != null)
            {
                Int64 loggedId = Conversion.ToBigInt(context.HttpContext.Session.GetString("BLUEMORMON_LoggedUserId"));
                if(loggedId <= 0)
                {
                    context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid session" });
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            
        }
    }
}
