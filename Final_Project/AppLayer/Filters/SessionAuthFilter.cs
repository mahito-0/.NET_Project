using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppLayer.Filters
{
    public class SessionAuthAttribute : ActionFilterAttribute
    {
        public string Roles { get; set; }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var username = session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
                return;
            }

            if (!string.IsNullOrEmpty(Roles))
            {
                var userRole = session.GetString("Role");
                if (string.IsNullOrEmpty(userRole))
                {
                    context.Result = new RedirectToActionResult("Login", "User", null);
                    return;
                }

                var allowedRoles = Roles.Split(',').Select(r => r.Trim()).ToList();
                if (!allowedRoles.Contains(userRole, StringComparer.OrdinalIgnoreCase))
                {
                    context.Result = new RedirectToActionResult("Dashboard", "User", null);
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
