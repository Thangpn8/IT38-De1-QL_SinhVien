using Microsoft.AspNetCore.Identity;

namespace QLSinhVien.Infrastructure;

/// <summary>
/// Câu lỗi tiếng Việt cho ASP.NET Identity (mật khẩu, email trùng, vai trò...).
/// Đăng ký trong Program.cs bằng .AddErrorDescriber&lt;VietnameseIdentityErrorDescriber&gt;().
/// </summary>
public class VietnameseIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

    // Mật khẩu
    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"Mật khẩu phải có ít nhất {length} ký tự.");
    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "Mật khẩu phải có ít nhất 1 ký tự đặc biệt (ví dụ @ # ! $).");
    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "Mật khẩu phải có ít nhất 1 chữ hoa (A–Z).");
    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "Mật khẩu phải có ít nhất 1 chữ thường (a–z).");
    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "Mật khẩu phải có ít nhất 1 chữ số (0–9).");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Error(nameof(PasswordRequiresUniqueChars), $"Mật khẩu phải có ít nhất {uniqueChars} ký tự khác nhau.");
    public override IdentityError PasswordMismatch() =>
        Error(nameof(PasswordMismatch), "Mật khẩu hiện tại không đúng.");
    public override IdentityError UserAlreadyHasPassword() =>
        Error(nameof(UserAlreadyHasPassword), "Tài khoản đã có mật khẩu.");

    // Tài khoản / email (app dùng email làm tên đăng nhập)
    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), $"Email {userName} đã được dùng cho tài khoản khác.");
    public override IdentityError DuplicateEmail(string email) =>
        Error(nameof(DuplicateEmail), $"Email {email} đã được dùng cho tài khoản khác.");
    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), $"Tên đăng nhập {userName} không hợp lệ.");
    public override IdentityError InvalidEmail(string? email) =>
        Error(nameof(InvalidEmail), $"Email {email} không hợp lệ.");
    public override IdentityError InvalidToken() =>
        Error(nameof(InvalidToken), "Mã xác nhận không hợp lệ hoặc đã hết hạn.");
    public override IdentityError ConcurrencyFailure() =>
        Error(nameof(ConcurrencyFailure), "Dữ liệu tài khoản vừa bị thay đổi ở nơi khác, vui lòng thử lại.");
    public override IdentityError UserLockoutNotEnabled() =>
        Error(nameof(UserLockoutNotEnabled), "Tài khoản này không bật chức năng khóa.");
    public override IdentityError DefaultError() =>
        Error(nameof(DefaultError), "Đã có lỗi xảy ra, vui lòng thử lại.");

    // Vai trò
    public override IdentityError UserAlreadyInRole(string role) =>
        Error(nameof(UserAlreadyInRole), $"Tài khoản đã có vai trò {Roles.DisplayName(role)}.");
    public override IdentityError UserNotInRole(string role) =>
        Error(nameof(UserNotInRole), $"Tài khoản không có vai trò {Roles.DisplayName(role)}.");
    public override IdentityError DuplicateRoleName(string role) =>
        Error(nameof(DuplicateRoleName), $"Vai trò {role} đã tồn tại.");
    public override IdentityError InvalidRoleName(string? role) =>
        Error(nameof(InvalidRoleName), $"Tên vai trò {role} không hợp lệ.");
}
