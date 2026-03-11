using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NeologicApi.Constants;
using NeologicApi.Services;

namespace NeologicApi.Filters;

/// <summary>
/// Enforces: non-admin users must be active and have a valid subscription (SubscriptionEndDate > now).
/// Admins always pass. Use on controllers/actions that require an active subscription.
/// </summary>
public class SubscriptionAuthorizationFilter : IAsyncAuthorizationFilter
{
    private readonly ISubscriptionAccessService _subscriptionAccess;

    public SubscriptionAuthorizationFilter(ISubscriptionAccessService subscriptionAccess)
    {
        _subscriptionAccess = subscriptionAccess;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            return;

        var role = context.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        if (string.Equals(role, Roles.Admin, StringComparison.OrdinalIgnoreCase))
            return;

        var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            context.Result = new ForbidResult();
            return;
        }

        var canAccess = await _subscriptionAccess.CanAccessAsync(userId);
        if (!canAccess)
        {
            context.Result = new ObjectResult(new { success = false, message = "Account is disabled or subscription has expired." })
            {
                StatusCode = 403
            };
        }
    }
}
