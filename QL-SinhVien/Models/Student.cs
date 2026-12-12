using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QLSinhVien.Infrastructure;
namespace QLSinhVien.Models;

public class Student
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên."), StringLength(20, ErrorMessage = "Mã sinh viên tối đa {1} ký tự."), Display(Name = "Mã sinh viên")] public string StudentCode { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập họ và tên."), StringLength(120, ErrorMessage = "Họ và tên tối đa {1} ký tự."), Display(Name = "Họ và tên")] public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập ngày sinh."), DataType(DataType.Date), Display(Name = "Ngày sinh"), BirthDate(16, 70)]
    public DateTime? DateOfBirth { get; set; }
    [StringLength(20, ErrorMessage = "Giới tính tối đa {1} ký tự.")] public string? Gender { get; set; }
    [EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(160, ErrorMessage = "Email tối đa {1} ký tự.")] public string? Email { get; set; }
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ."), StringLength(30, ErrorMessage = "Số điện thoại tối đa {1} ký tự.")] public string? Phone { get; set; }
    [StringLength(250, ErrorMessage = "Địa chỉ tối đa {1} ký tự.")] public string? Address { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn lớp hành chính.")] public int ClassRoomId { get; set; }
    [BindNever, ValidateNever] public ClassRoom ClassRoom { get; set; } = null!;
    [BindNever] public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    /// <summary>Tài khoản đăng nhập của sinh viên (null nếu sinh viên chưa đăng ký).</summary>
    [BindNever, ValidateNever] public string? UserId { get; set; }
    [BindNever, ValidateNever] public ApplicationUser? User { get; set; }
}
