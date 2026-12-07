using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Services;

public sealed class StudentReportService(ApplicationDbContext db)
{
    public async Task<StudentReportViewModel?> BuildAsync(int? departmentId, int? cohortId,
        int? classRoomId, CancellationToken cancellationToken)
    {
        var departments = await db.Departments.AsNoTracking().OrderBy(d => d.Code)
            .Select(d => new FilterOption(d.Id, d.Code, d.Name)).ToListAsync(cancellationToken);
        var cohorts = await db.Cohorts.AsNoTracking().OrderByDescending(c => c.StartYear).ThenBy(c => c.Code)
            .Select(c => new FilterOption(c.Id, c.Code, c.Name)).ToListAsync(cancellationToken);
        var classes = await db.ClassRooms.AsNoTracking().OrderBy(c => c.ClassCode)
            .Select(c => new FilterOption(c.Id, c.ClassCode, c.Name)).ToListAsync(cancellationToken);

        var department = departments.Find(x => x.Id == departmentId);
        var cohort = cohorts.Find(x => x.Id == cohortId);
        var classRoom = classes.Find(x => x.Id == classRoomId);
        if ((departmentId.HasValue && department is null) || (cohortId.HasValue && cohort is null) ||
            (classRoomId.HasValue && classRoom is null)) return null;

        // Count in SQL from the class catalog so classes with no students still appear.
        var query = db.ClassRooms.AsNoTracking();
        if (departmentId.HasValue) query = query.Where(c => c.DepartmentId == departmentId.Value);
        if (cohortId.HasValue) query = query.Where(c => c.CohortId == cohortId.Value);
        if (classRoomId.HasValue) query = query.Where(c => c.Id == classRoomId.Value);
        var rows = await query.OrderBy(c => c.ClassCode).ThenBy(c => c.Id)
            .Select(c => new ReportClassRow(c.Id, c.ClassCode, c.Name,
                c.DepartmentId, c.Department.Code, c.Department.Name,
                c.CohortId, c.Cohort.Code, c.Cohort.Name, c.Students.Count()))
            .ToListAsync(cancellationToken);

        return new StudentReportViewModel
        {
            DepartmentId = departmentId,
            CohortId = cohortId,
            ClassRoomId = classRoomId,
            DepartmentLabel = department?.Label ?? "Tất cả",
            CohortLabel = cohort?.Label ?? "Tất cả",
            ClassRoomLabel = classRoom?.Label ?? "Tất cả",
            DepartmentOptions = ToSelectList(departments),
            CohortOptions = ToSelectList(cohorts),
            ClassRoomOptions = ToSelectList(classes),
            TotalStudents = rows.Sum(x => x.StudentCount),
            Classes = rows,
            ByDepartment = rows.GroupBy(x => (x.DepartmentId, x.DepartmentCode, x.DepartmentName))
                .Select(g => new ReportGroupRow(g.Key.DepartmentCode, g.Key.DepartmentName,
                    g.Count(), g.Sum(x => x.StudentCount)))
                .OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase).ToList(),
            ByCohort = rows.GroupBy(x => (x.CohortId, x.CohortCode, x.CohortName))
                .Select(g => new ReportGroupRow(g.Key.CohortCode, g.Key.CohortName,
                    g.Count(), g.Sum(x => x.StudentCount)))
                .OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase).ToList()
        };
    }

    private static List<SelectListItem> ToSelectList(IEnumerable<FilterOption> options) => options
        .Select(x => new SelectListItem(x.Label, x.Id.ToString(CultureInfo.InvariantCulture))).ToList();

    private sealed record FilterOption(int Id, string Code, string Name)
    {
        public string Label => $"{Code} — {Name}";
    }
}
