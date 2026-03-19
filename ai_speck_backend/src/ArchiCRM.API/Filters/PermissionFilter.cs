using ArchiCRM.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ArchiCRM.API.Filters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RequirePermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _permission;

    public RequirePermissionAttribute(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (!user.Identity?.IsAuthenticated ?? true)
            throw new ForbiddenException("Нет прав доступа");

        var hasPermission = user.Claims
            .Where(c => c.Type == "permission")
            .Any(c => c.Value == _permission || (_permission.EndsWith(".*") && c.Value.StartsWith(_permission[..^2])));

        if (!hasPermission)
            throw new ForbiddenException("Нет прав доступа");
    }
}
