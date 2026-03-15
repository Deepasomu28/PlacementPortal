using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace naariBazaar.Models
{
    public class JwtSetting
    {
        public string Issuer { get; set; }
        public int AccessTokenExpireMinutes { get; set; }
        public int RefreshTokenExpireDays { get; set; }
        public int AccessTokenRefreshMinutes { get; set; }
        public string SecretKey { get; set; }
    }
}
