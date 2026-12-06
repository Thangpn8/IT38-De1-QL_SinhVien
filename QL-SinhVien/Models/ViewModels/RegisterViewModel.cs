using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
