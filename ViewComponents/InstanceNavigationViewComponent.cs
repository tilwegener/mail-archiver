using MailArchiver.Data;
using MailArchiver.Models;
using MailArchiver.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MailArchiver.ViewComponents;

public sealed class InstanceNavigationViewComponent(
    MailArchiverDbContext db,
    IAuthenticationService authentication) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Both existing instance-management entry points are admin-only.
        if (!authentication.IsCurrentUserAdmin(HttpContext))
            return Content(string.Empty);

        var token = HttpContext.RequestAborted;
        var hasMailcow = await db.MailcowInstances.AnyAsync(token);
        var hasMicrosoft365 = await db.MailAccounts.AnyAsync(
            account => account.Provider == ProviderType.M365 && account.IsEnabled
                && account.TenantId != null && account.TenantId.Trim() != "", token);

        var controller = ViewContext.RouteData.Values["Controller"]?.ToString();
        var action = ViewContext.RouteData.Values["Action"]?.ToString();
        return View(new InstanceNavigation(
            hasMailcow, hasMicrosoft365, controller == "Mailcow",
            controller == "MailAccounts" && action is ("Microsoft365Instances" or "TenantManagement")));
    }
}

public sealed record InstanceNavigation(
    bool HasMailcow, bool HasMicrosoft365, bool IsMailcow, bool IsMicrosoft365);
