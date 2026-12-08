using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Controllers;

public class AccountController(SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager, ApplicationDbContext db) : Controller
{
    // [AllowAnonymous] cho người chưa đăng nhập vào được. Thiếu nó thì muốn vào trang login lại phải login trước.
    //NoStore cấm trình duyệt cache trang này.
    [HttpGet, AllowAnonymous]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return User.IsInRole(Roles.Student) ? RedirectToAction("Index", "Profile") : RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await signInManager.PasswordSignInAsync(model.Email, model.Password,
            model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            HttpContext.Session.SetString("LastLoginUtc", DateTime.UtcNow.ToString("O"));
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);
            // Sinh viên vào thẳng hồ sơ của mình.
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is not null && await userManager.IsInRoleAsync(user, Roles.Student))
                return RedirectToAction("Index", "Profile");
            return RedirectToAction("Index", "Home");
        }
        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Tài khoản đang bị khóa (đăng nhập sai nhiều lần hoặc bị quản trị viên khóa). Vui lòng thử lại sau hoặc liên hệ quản trị viên."
            : "Email hoặc mật khẩu không đúng.");
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    /// <summary>
    /// Sinh viên tự tạo tài khoản: tìm hồ sơ theo mã SV + ngày sinh rồi gắn tài khoản mới vào hồ sơ đó.
    /// Thông báo lỗi dùng chung cho cả hai trường để không lộ mã sinh viên nào đang tồn tại.
    /// </summary>
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var code = model.StudentCode.Trim().ToUpperInvariant();
        var dob = model.DateOfBirth!.Value.Date;
        var student = await db.Students.FirstOrDefaultAsync(s => s.StudentCode.ToUpper() == code
            && s.DateOfBirth >= dob && s.DateOfBirth < dob.AddDays(1));
        if (student is null)
        {
            ModelState.AddModelError(string.Empty, "Mã sinh viên hoặc ngày sinh không đúng với hồ sơ của nhà trường.");
            return View(model);
        }
        if (student.UserId is not null)
        {
            ModelState.AddModelError(string.Empty, "Hồ sơ sinh viên này đã có tài khoản. Nếu quên mật khẩu, hãy liên hệ quản trị viên.");
            return View(model);
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(), Email = model.Email.Trim(),
            FullName = student.FullName, CreatedAtUtc = DateTime.UtcNow
        };
        var result = await userManager.CreateAsync(user, model.Password);
        if (result.Succeeded) result = await userManager.AddToRoleAsync(user, Roles.Student);
        if (!result.Succeeded)
        {
            // Email cũng là tên đăng nhập nên Identity báo trùng 2 lần (UserName + Email): Distinct để chỉ hiện 1 dòng.
            foreach (var message in result.Errors.Select(e => e.Description).Distinct()) ModelState.AddModelError(string.Empty, message);
            return View(model);
        }
        student.UserId = user.Id;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        await signInManager.SignInAsync(user, isPersistent: false);
        HttpContext.Session.SetString("LastLoginUtc", DateTime.UtcNow.ToString("O"));
        return RedirectToAction("Index", "Profile");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    // Mọi vai trò đều tự đổi được mật khẩu của mình (menu tên người dùng > Đổi mật khẩu).
    [HttpGet, Authorize]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty,
                    error.Code == "PasswordMismatch" ? "Mật khẩu hiện tại không đúng." : error.Description);
            return View(model);
        }
        await signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Đổi mật khẩu thành công.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
