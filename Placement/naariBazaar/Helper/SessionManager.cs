using naariBazaar.Models;
using Core.Models;
using Core.Entities;

namespace naariBazaar.Helper
{
    public class SessionManager
    {
        private readonly ISession _session;
        public SessionManager(IHttpContextAccessor httpContextAccessor)
        {
            _session = httpContextAccessor.HttpContext.Session;
        }
        public Int64 LoggedUserId
        {
            get
            {
                return Conversion.ToBigInt(_session.GetString("naariBazaar_LoggedUserId"));
            }
            set
            {
                _session.SetString("naariBazaar_LoggedUserId", value.ToString());
            }
        }
        public string DisplayName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_DisplayName"));
            }
            set
            {
                _session.SetString("naariBazaar_DisplayName", value.ToString());
            }
        }
        public bool IsAdmin
        {
            get
            {
                return Conversion.ToBool(_session.GetString("naariBazaar_IsAdmin"));
            }
            set
            {
                _session.SetString("naariBazaar_IsAdmin", value.ToString());
            }
        }
       
        public string UserName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_UserName"));
            }
            set
            {
                _session.SetString("naariBazaar_UserName", value);
            }
        }

        public string Name
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_Name"));
            }
            set
            {
                _session.SetString("naariBazaar_Name", value);
            }
        }
        public string ProfilePic
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_ProfilePic"));
            }
            set
            {
                _session.SetString("naariBazaar_ProfilePic", value);
            }
        }
        public string RoleName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_RoleName"));
            }
            set
            {
                _session.SetString("naariBazaar_RoleName", value);
            }
        }
        public string FirstName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_FirstName"));
            }
            set
            {
                _session.SetString("naariBazaar_FirstName", value.ToString());
            }
        }

        public string LastName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_LastName"));
            }
            set
            {
                _session.SetString("naariBazaar_LastName", value.ToString());
            }
        }
       

        public string HostName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_HostName"));
            }
            set
            {
                _session.SetString("naariBazaar_HostName", value.ToString());
            }
        }

        public string BaseApiUrl
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_BaseApiUrl"));
            }
            set
            {
                _session.SetString("naariBazaar_BaseApiUrl", value.ToString());
            }
        }

        public string BaseSiteUrl
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_BaseSiteUrl"));
            }
            set
            {
                _session.SetString("naariBazaar_BaseSiteUrl", value.ToString());
            }
        }

        public string CompanyName
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_CompanyName"));
            }
            set
            {
                _session.SetString("naariBazaar_CompanyName", value.ToString());
            }
        }

        public string CompanyLogo
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_CompanyLogo"));
            }
            set
            {
                _session.SetString("naariBazaar_CompanyLogo", value.ToString());
            }
        }
        public int NotificationCount
        {
            get
            {
                return Conversion.ToInteger(_session.GetString("naariBazaar_NotificationCount"));
            }
            set
            {
                _session.SetString("naariBazaar_NotificationCount", value.ToString());
            }
        }
        public string PermissionList
        {
            get
            {
                return Conversion.ToString(_session.GetString("naariBazaar_PermissionList"));
            }
            set
            {
                _session.SetString("naariBazaar_PermissionList", value ?? "[]");
            }
        }

        public void ClearSession()
        {
            _session.Clear();
        }       
    }
}
