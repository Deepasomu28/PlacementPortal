using naariBazaar.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Core.Models;

namespace naariBazaar.Helper
{
    public class CookieManager
    {
        private readonly IHttpContextAccessor _contextAccesor;
        private readonly JwtSetting jwtData;
        public CookieManager(IHttpContextAccessor httpContextAccessor, IOptions<JwtSetting> jwtSetting)
        {
            _contextAccesor = httpContextAccessor;
            jwtData = jwtSetting.Value;
        }

        #region Cookie related methods
        public string GetCookie(string keyName)
        {
            string cookieValue = Conversion.ToString(_contextAccesor.HttpContext.Request.Cookies[keyName]);
            cookieValue = EncryptionInfo.DecryptData(cookieValue, jwtData, false);
            return cookieValue;
        }

        public T GetCookieObject<T>(string keyName)
        {
            string cookieValue = Conversion.ToString(_contextAccesor.HttpContext.Request.Cookies[keyName]);
            cookieValue = EncryptionInfo.DecryptData(cookieValue, jwtData, false);
            return JsonConvert.DeserializeObject<T>(cookieValue);
        }
        #endregion
    }
}
