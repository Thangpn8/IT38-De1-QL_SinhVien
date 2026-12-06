using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    /// <summary>Hồ sơ sinh viên gắn với tài khoản (chỉ có ở tài khoản vai trò Sinh viên).</summary>
    public Student? Student { get; set; }
}
