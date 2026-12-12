namespace QLSinhVien.Infrastructure;

/// <summary>
/// Luật mật khẩu dùng cho [RegularExpression] trong ViewModel để trình duyệt báo lỗi ngay.
/// Phải khớp với options.Password trong Program.cs (Identity vẫn kiểm tra lại ở server).
/// </summary>
public static class PasswordRules
{
    public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$";
    public const string Message = "Mật khẩu cần có chữ hoa, chữ thường, số và ký tự đặc biệt.";
}
