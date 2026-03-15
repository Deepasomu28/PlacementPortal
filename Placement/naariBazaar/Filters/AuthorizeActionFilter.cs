using naariBazaar.Constants;
using naariBazaar.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Core.Models;

namespace naariBazaar.Filters
{
    public class AuthorizeActionFilter : IAuthorizationFilter
    {
        public GlobalData globalValue { get; set; }
        private readonly JwtSetting jwtData;
        public AuthorizeActionFilter(GlobalData globalInfo, IOptions<JwtSetting> jwtSetting)
        {
            globalValue = globalInfo;
            jwtData = jwtSetting.Value;

        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            bool isValid = false;
            string cookieValue = "";
            try
            {
                cookieValue = Conversion.ToString(context.HttpContext.Request.Cookies[ConstantData.USER_DATA]);
                cookieValue = EncryptionInfo.DecryptData(cookieValue, jwtData, false);
                globalValue = JsonConvert.DeserializeObject<GlobalData>(cookieValue);

                if (globalValue != null && globalValue.LoggedUserData != null && globalValue.LoggedUserData.Id > 0)
                {
                    isValid = true;
                }
            }
            catch (Exception ex)
            {
                cookieValue = "-->" + ex.Message;
                isValid = false;
            }

            if (!isValid)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid Authorize - " + cookieValue });
            }
        }
    }
}
