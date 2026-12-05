using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models;

public class Department
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
}
