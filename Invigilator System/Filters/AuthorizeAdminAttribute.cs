using Invigilator_System.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Invigilator_System.Filters // Use your real namespace here
{
    public class AuthorizeAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var db = context.HttpContext.RequestServices.GetService<ApplicationDbContext>();

            // Allow access to /Admin/Create if no admins exist
            if (!db.Users.Any(u => u.Role == "Admin"))
            {
                base.OnActionExecuting(context);
                return;
            }

            // Check session if admin exists
            var role = context.HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }

            base.OnActionExecuting(context);
        }

    }
}
