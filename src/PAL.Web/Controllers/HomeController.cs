using PAL.Application.Features.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace PAL.Web.Controllers;

public sealed class HomeController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var summary = await dashboardService.GetSummaryAsync(cancellationToken);
        return View(summary);
    }
}
