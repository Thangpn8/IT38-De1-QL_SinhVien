using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models.ViewModels;

public sealed class CatalogInput
{
    [Required(ErrorMessage = "Vui lòng nhập mã."), StringLength(30, ErrorMessage = "Mã tối đa 30 ký tự.")]
    public string Code { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập tên."), StringLength(120, ErrorMessage = "Tên tối đa 120 ký tự.")]
    public string Name { get; set; } = string.Empty;
    [Range(1900, 2100, ErrorMessage = "Năm bắt đầu phải từ 1900 đến 2100.")]
    public int? StartYear { get; set; }
    public int? DepartmentId { get; set; }
    public int? CohortId { get; set; }
}

// Count: số lớp (với khoa, khóa) hoặc số sinh viên (với lớp).
public sealed record CatalogRow(int Id, string Code, string Name, int? StartYear = null,
    string? Department = null, string? Cohort = null, int Count = 0)
{
    // Khóa học 4 năm: năm kết thúc tính từ năm bắt đầu, không lưu trong CSDL.
    public int? EndYear => StartYear + 4;
}

public sealed class CatalogIndexViewModel
{
    public required string Kind { get; init; }
    public required string Label { get; init; }
    public required IReadOnlyList<CatalogRow> Rows { get; init; }
    public string Search { get; init; } = string.Empty;
}
