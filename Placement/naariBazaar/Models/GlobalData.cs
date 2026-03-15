using System;
using System.Collections.Generic;

namespace naariBazaar.Models
{
    public class GlobalData
    {
        public string BaseAPIUrl { get; set; } = "";

        public UserModel? LoggedUserData { get; set; }
        public string AuthToken { get; set; } = "";
    }
}
