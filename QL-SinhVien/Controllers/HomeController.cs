using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLSinhVien.Services;

namespace QLSinhVien.Controllers;

[Authorize]
public class HomeController(IStudentStatisticsService statistics) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await statistics.GetDashboardAsync(cancellationToken));

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]
    public IActionResult About() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
