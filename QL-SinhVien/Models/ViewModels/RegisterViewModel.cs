using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models.ViewModels;

/// <summary>Sinh viên tự đăng ký: mã SV và ngày sinh phải khớp hồ sơ do nhà trường nhập trước.</summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên."), StringLength(20), Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập ngày sinh."), DataType(DataType.Date), Display(Name = "Ngày sinh")]
    public DateTime? DateOfBirth { get; set; }
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
