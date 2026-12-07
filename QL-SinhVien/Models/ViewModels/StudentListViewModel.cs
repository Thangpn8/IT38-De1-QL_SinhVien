using QLSinhVien.Models;
namespace QLSinhVien.Models.ViewModels;
public class StudentListViewModel
{
    public List<Student> Students { get; set; } = new();
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public int? CohortId { get; set; }
    public int? ClassRoomId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public List<Department> Departments { get; set; } = new();
    public List<Cohort> Cohorts { get; set; } = new();
    public List<ClassRoom> ClassRooms { get; set; } = new();
}
