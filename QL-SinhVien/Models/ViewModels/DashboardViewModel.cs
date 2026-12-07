namespace QLSinhVien.Models.ViewModels;
public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalDepartments { get; set; }
    public int TotalClasses { get; set; }
    public int TotalMembers { get; set; }
    public List<DepartmentStatisticViewModel> ByDepartment { get; set; } = new();
}
public class DepartmentStatisticViewModel
{
    public string DepartmentName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}
