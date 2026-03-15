using Core.Entities;

namespace naariBazaar.Models
{
    public class UserModel : Common
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string InitialName { get; set; } = "";
        public string EmailId { get; set; } = "";
        public string ProfilePic { get; set; } = "";
        public string DesignationName { get; set; } = "";
        public string UserType { get; set; } = "";
        public bool IsActive { get; set; } = false;
        public bool IsLocked { get; set; } =false;
        public bool IsAdmin { get; set; } = false;
        public bool IsBoss { get; set; } = false;
        public bool IsRequireOtp { get; set; } = false;
        public bool IsStaticPassword { get; set; } = false;
        public Int64 CompanyId { get; set; } = 0;
        public int NotificationCount { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string RoleName { get; set; } = "";
        public string LoginType { get; set; }

        public string PermissionList { get; set; }


    }
}
