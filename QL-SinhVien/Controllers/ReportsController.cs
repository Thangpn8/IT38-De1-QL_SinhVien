using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLSinhVien.Infrastructure;
using QLSinhVien.Services;

namespace QLSinhVien.Controllers;

[Authorize(Roles = Roles.Management)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class ReportsController(StudentReportService reports) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? departmentId, int? cohortId, int? classRoomId,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest("Bộ lọc báo cáo không hợp lệ.");
        var report = await reports.BuildAsync(departmentId, cohortId, classRoomId, cancellationToken);
        return report is null ? BadRequest("Khoa, khóa hoặc lớp đã chọn không tồn tại.") : View(report);
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel(int? departmentId, int? cohortId, int? classRoomId,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest("Bộ lọc báo cáo không hợp lệ.");
        var report = await reports.BuildAsync(departmentId, cohortId, classRoomId, cancellationToken);
        if (report is null) return BadRequest("Khoa, khóa hoặc lớp đã chọn không tồn tại.");

        var exportedAt = DateTimeOffset.UtcNow;
        var file = StudentReportExcel.Create(report, exportedAt, cancellationToken);
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            FormattableString.Invariant($"BaoCao_SinhVien_{exportedAt:yyyyMMdd_HHmmss}_UTC.xlsx"));
    }
}
