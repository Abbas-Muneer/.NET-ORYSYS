using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LoanManagement.Mvc.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireLoginAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var isAuthenticated = context.HttpContext.Session.GetString("IsAuthenticated") == "true";
        if (isAuthenticated)
        {
            return;
        }

        context.Result = new RedirectToActionResult("Login", "Auth", null);
    }
}
