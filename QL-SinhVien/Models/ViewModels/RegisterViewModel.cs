using System.ComponentModel.DataAnnotations;
using QLSinhVien.Infrastructure;
namespace QLSinhVien.Models.ViewModels;

/// <summary>Sinh viên tự đăng ký: mã SV và ngày sinh phải khớp hồ sơ do nhà trường nhập trước.</summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên."), StringLength(20, ErrorMessage = "Mã sinh viên tối đa {1} ký tự."), Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập ngày sinh."), DataType(DataType.Date), Display(Name = "Ngày sinh"), BirthDate(16, 70)]
    public DateTime? DateOfBirth { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu từ {2} đến {1} ký tự.")]
    [RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu."), Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    [DataType(DataType.Password), Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
