using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using naariBazaar.Helper;

namespace naariBazaar.Filters
{
    public class HasPermissionAttribute : ActionFilterAttribute
    {
        private readonly string _module;

        public HasPermissionAttribute(string module)
        {
            _module = module.ToLower();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var sessionData = context.HttpContext.RequestServices
                .GetService(typeof(SessionManager)) as SessionManager;

            if (sessionData == null)
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid session" });
                return;
            }

            // 🔹 Deserialize permission list from session string
            var permissionJson = sessionData.PermissionList ?? "[]";
            var permissions = JsonConvert.DeserializeObject<List<PermissionModule>>(permissionJson);

            // 🔹 Admin auto allow
            if (sessionData.IsAdmin)
                return;

            if (permissions == null ||
                !permissions.Any(p =>
                    p.Module.ToLower() == _module && p.View))
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { message = "Invalid session" });
            }
        
    }
    }

}

