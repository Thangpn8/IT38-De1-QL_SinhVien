using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;
using QLSinhVien.Models.ViewModels;
using QLSinhVien.Services;

namespace QLSinhVien.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(UserManager<ApplicationUser> userManager, IStudentStatisticsService statistics) : Controller
{
    public async Task<IActionResult> Users()
    {
        var users = await userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        var rows = new List<AdminUserRowViewModel>();
        foreach (var user in users)
            rows.Add(new AdminUserRowViewModel(user.Id, user.FullName, user.Email ?? "", string.Join(", ", (await userManager.GetRolesAsync(user)).Select(Roles.DisplayName))));
        return View(rows);
    }

    public IActionResult CreateUser() => View(new AdminCreateUserViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(AdminCreateUserViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser { UserName = model.Email.Trim(), Email = model.Email.Trim(), FullName = model.FullName.Trim(), EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, model.Role);
            statistics.Invalidate();
            TempData["Success"] = $"Đã tạo tài khoản {Roles.DisplayName(model.Role)}.";
            return RedirectToAction(nameof(Users));
        }
        foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
        return View(model);
    }
}

public record AdminUserRowViewModel(string Id, string FullName, string Email, string Roles);
