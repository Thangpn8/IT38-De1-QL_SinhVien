using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace QLSinhVien.Models;

public class Student
{
    public int Id { get; set; }
    [Required, StringLength(20), Display(Name = "Mã sinh viên")] public string StudentCode { get; set; } = string.Empty;
    [Required, StringLength(120), Display(Name = "Họ và tên")] public string FullName { get; set; } = string.Empty;
    [DataType(DataType.Date)] public DateTime? DateOfBirth { get; set; }
    [StringLength(20)] public string? Gender { get; set; }
    [EmailAddress, StringLength(160)] public string? Email { get; set; }
    [Phone, StringLength(30)] public string? Phone { get; set; }
    [StringLength(250)] public string? Address { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn lớp hành chính.")] public int ClassRoomId { get; set; }
    [BindNever, ValidateNever] public ClassRoom ClassRoom { get; set; } = null!;
    [BindNever] public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    /// <summary>Tài khoản đăng nhập của sinh viên (null nếu sinh viên chưa đăng ký).</summary>
    [BindNever, ValidateNever] public string? UserId { get; set; }
    [BindNever, ValidateNever] public ApplicationUser? User { get; set; }
}
