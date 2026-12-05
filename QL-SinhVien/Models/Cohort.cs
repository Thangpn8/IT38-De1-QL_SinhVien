using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models;

public class Cohort
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Name { get; set; } = string.Empty;
    public int StartYear { get; set; }
    public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
}
