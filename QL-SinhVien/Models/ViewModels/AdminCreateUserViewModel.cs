using System.ComponentModel.DataAnnotations;
using QLSinhVien.Infrastructure;
namespace QLSinhVien.Models.ViewModels;

public class AdminCreateUserViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên."), StringLength(100, MinimumLength = 2, ErrorMessage = "Họ và tên từ {2} đến {1} ký tự."), Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu tạm."), StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu từ {2} đến {1} ký tự.")]
    [RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message), DataType(DataType.Password), Display(Name = "Mật khẩu tạm")]
    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng chọn vai trò."), RegularExpression("^(Admin|GiaoVu)$", ErrorMessage = "Vai trò không hợp lệ."), Display(Name = "Vai trò")]
    public string Role { get; set; } = "GiaoVu";
}
