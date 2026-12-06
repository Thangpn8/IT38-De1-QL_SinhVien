using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models.ViewModels;

public class AdminCreateUserViewModel
{
    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password), Display(Name = "Mật khẩu tạm")]
    public string Password { get; set; } = string.Empty;
    [Required, RegularExpression("^(Admin|Member)$", ErrorMessage = "Vai trò không hợp lệ."), Display(Name = "Vai trò")]
    public string Role { get; set; } = "Member";
}
