using System.ComponentModel.DataAnnotations;
namespace QLSinhVien.Models;

public class ClassRoom
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string ClassCode { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public int CohortId { get; set; }
    public Cohort Cohort { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
