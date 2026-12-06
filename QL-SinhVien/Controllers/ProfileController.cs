using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Controllers;

/// <summary>
/// Hồ sơ của sinh viên đang đăng nhập. Không nhận id từ URL: hồ sơ luôn tìm theo tài khoản đang đăng nhập,
/// nên không thể xem hồ sơ người khác bằng cách sửa đường dẫn.
/// </summary>
[Authorize(Roles = Roles.Student)]
public class ProfileController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var student = await FindMineAsync(track: false);
        return student is null ? View("NoProfile") : View(student);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var student = await FindMineAsync(track: false);
        if (student is null) return View("NoProfile");
        ViewData["Student"] = student;
        return View(new ProfileEditViewModel { Email = student.Email, Phone = student.Phone, Address = student.Address });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel model)
    {
        var student = await FindMineAsync(track: true);
        if (student is null) return View("NoProfile");
        if (!ModelState.IsValid)
        {
            ViewData["Student"] = student;
            return View(model);
        }
        student.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        student.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        student.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thông tin liên hệ.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Student?> FindMineAsync(bool track)
    {
        var userId = userManager.GetUserId(User);
        var query = db.Students.Include(s => s.ClassRoom).ThenInclude(c => c.Department)
            .Include(s => s.ClassRoom).ThenInclude(c => c.Cohort).AsQueryable();
        if (!track) query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(s => s.UserId == userId);
    }
}
