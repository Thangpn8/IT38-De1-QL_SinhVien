using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models.ViewModels;

/// <summary>Sinh viên chỉ được sửa thông tin liên hệ; mã SV, họ tên, ngày sinh, lớp do quản trị viên quản lý.</summary>
public class ProfileEditViewModel
{
    [EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(160, ErrorMessage = "Email tối đa {1} ký tự."), Display(Name = "Email liên hệ")]
    public string? Email { get; set; }
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ."), StringLength(30, ErrorMessage = "Số điện thoại tối đa {1} ký tự."), Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }
    [StringLength(250, ErrorMessage = "Địa chỉ tối đa {1} ký tự."), Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
