using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;
using QLSinhVien.Models.ViewModels;
using QLSinhVien.Services;

namespace QLSinhVien.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(UserManager<ApplicationUser> userManager, ApplicationDbContext db,
    IStudentStatisticsService statistics) : Controller
{
    public async Task<IActionResult> Users(string? role)
    {
        if (role is not null && !Roles.All.Contains(role)) role = null;
        var users = role is null
            ? await userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync()
            : (await userManager.GetUsersInRoleAsync(role)).OrderBy(u => u.Email).ToList();
        var studentCodes = await db.Students.AsNoTracking().Where(s => s.UserId != null)
            .ToDictionaryAsync(s => s.UserId!, s => s.StudentCode);
        var me = userManager.GetUserId(User);

        var rows = new List<UserRowViewModel>();
        foreach (var user in users)
        {
            rows.Add(new UserRowViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = await userManager.GetRolesAsync(user),
                StudentCode = studentCodes.GetValueOrDefault(user.Id),
                IsLocked = IsLocked(user),
                IsCurrentUser = user.Id == me
            });
        }
        return View(new UserListViewModel { Role = role, Users = rows });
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
        foreach (var message in result.Errors.Select(e => e.Description).Distinct()) ModelState.AddModelError(string.Empty, message);
        return View(model);
    }

    // Khóa / mở khóa tài khoản. Đổi security stamp để phiên đang mở của người đó hết hiệu lực (tối đa 1 phút).
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id, string? role)
    {
        if (id == userManager.GetUserId(User))
        {
            TempData["Error"] = "Không thể tự khóa tài khoản của chính mình.";
            return RedirectToAction(nameof(Users), new { role });
        }
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var locked = IsLocked(user);
        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, locked ? null : DateTimeOffset.MaxValue);
        await userManager.UpdateSecurityStampAsync(user);
        TempData["Success"] = locked ? $"Đã mở khóa tài khoản {user.Email}." : $"Đã khóa tài khoản {user.Email}.";
        return RedirectToAction(nameof(Users), new { role });
    }

    // Đặt lại mật khẩu tạm (app chưa gửi email nên Admin báo mật khẩu tạm cho người dùng).
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string id, string? role)
    {
        if (id == userManager.GetUserId(User))
        {
            TempData["Error"] = "Hãy dùng chức năng Đổi mật khẩu cho tài khoản của chính bạn.";
            return RedirectToAction(nameof(Users), new { role });
        }
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var temp = GenerateTempPassword();
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, temp);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Users), new { role });
        }
        await userManager.ResetAccessFailedCountAsync(user);
        TempData["Success"] = $"Mật khẩu tạm của {user.Email}: {temp} (nhắc người dùng đổi mật khẩu sau khi đăng nhập).";
        return RedirectToAction(nameof(Users), new { role });
    }

    private static bool IsLocked(ApplicationUser user) => user.LockoutEnd is { } end && end > DateTimeOffset.UtcNow;

    // Mật khẩu tạm đáp ứng chính sách: chữ hoa, chữ thường, số, ký tự đặc biệt.
    private static string GenerateTempPassword() =>
        $"Tmp@{RandomNumberGenerator.GetInt32(100000, 999999)}{(char)('a' + RandomNumberGenerator.GetInt32(26))}";
}
