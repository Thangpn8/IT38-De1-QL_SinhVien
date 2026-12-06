using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models.ViewModels;

/// <summary>Sinh viên chỉ được sửa thông tin liên hệ; mã SV, họ tên, ngày sinh, lớp do quản trị viên quản lý.</summary>
public class ProfileEditViewModel
{
    [EmailAddress, StringLength(160), Display(Name = "Email liên hệ")]
    public string? Email { get; set; }
    [Phone, StringLength(30), Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }
    [StringLength(250), Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
