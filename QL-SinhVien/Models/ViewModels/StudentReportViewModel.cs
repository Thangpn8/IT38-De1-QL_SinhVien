using Microsoft.AspNetCore.Mvc.Rendering;

namespace QLSinhVien.Models.ViewModels;

public sealed record ReportGroupRow(string Code, string Name, int ClassCount, int StudentCount);

public sealed record ReportClassRow(
    int Id, string Code, string Name,
    int DepartmentId, string DepartmentCode, string DepartmentName,
    int CohortId, string CohortCode, string CohortName, int StudentCount);

public sealed class StudentReportViewModel
{
    public int? DepartmentId { get; init; }
    public int? CohortId { get; init; }
    public int? ClassRoomId { get; init; }
    public string DepartmentLabel { get; init; } = "Tất cả";
    public string CohortLabel { get; init; } = "Tất cả";
    public string ClassRoomLabel { get; init; } = "Tất cả";
    public IReadOnlyList<SelectListItem> DepartmentOptions { get; init; } = [];
    public IReadOnlyList<SelectListItem> CohortOptions { get; init; } = [];
    public IReadOnlyList<SelectListItem> ClassRoomOptions { get; init; } = [];
    public IReadOnlyList<ReportGroupRow> ByDepartment { get; init; } = [];
    public IReadOnlyList<ReportGroupRow> ByCohort { get; init; } = [];
    public IReadOnlyList<ReportClassRow> Classes { get; init; } = [];
    public int TotalStudents { get; init; }
}
