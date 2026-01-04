using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NewPlatform.Filters
{
    public class AuthUserTypeAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public AuthUserTypeAttribute(string role)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userType = session.GetString("UserType");
            var userId = session.GetInt32("UserID");

            // إذا لم يكن مسجل أو النوع مختلف → تحويل لتسجيل الدخول
            if (userId == null || string.IsNullOrEmpty(userType) || userType != _role)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}
