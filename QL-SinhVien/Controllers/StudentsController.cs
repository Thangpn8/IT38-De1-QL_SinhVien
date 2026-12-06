using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;
using QLSinhVien.Services;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Controllers;

[Authorize(Roles = "Admin,Member")]
public class StudentsController(ApplicationDbContext db, IStudentStatisticsService statistics,
    UserManager<ApplicationUser> userManager) : Controller
{
    private const int PageSize = 10;

    public async Task<IActionResult> Index(string? search, int? departmentId, int? cohortId,
        int? classRoomId, int page = 1, CancellationToken cancellationToken = default)
    {
        search = NormalizeSearch(search);
        var query = FilteredStudents(search, departmentId, cohortId, classRoomId);
        var total = await query.CountAsync(cancellationToken);
        page = Math.Max(1, Math.Min(page, Math.Max(1, (int)Math.Ceiling(total / (double)PageSize))));
        var model = new StudentListViewModel
        {
            Search = search,
            DepartmentId = departmentId,
            CohortId = cohortId,
            ClassRoomId = classRoomId,
            Page = page,
            PageSize = PageSize,
            TotalCount = total,
            Students = await query.OrderBy(s => s.StudentCode).Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(cancellationToken),
            Departments = await db.Departments.AsNoTracking().OrderBy(d => d.Name).ToListAsync(cancellationToken),
            Cohorts = await db.Cohorts.AsNoTracking().OrderByDescending(c => c.StartYear).ToListAsync(cancellationToken),
            ClassRooms = await db.ClassRooms.AsNoTracking().Include(c => c.Department).Include(c => c.Cohort)
                .OrderBy(c => c.ClassCode).ToListAsync(cancellationToken)
        };
        HttpContext.Session.SetString("LastStudentSearch", search ?? string.Empty);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest") return PartialView("_StudentResults", model);
        return View(model);
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> ExportResults(string? search, int? departmentId, int? cohortId,
        int? classRoomId, CancellationToken cancellationToken)
    {
        search = NormalizeSearch(search);
        var rows = await FilteredStudents(search, departmentId, cohortId, classRoomId)
            .OrderBy(s => s.StudentCode)
            .Select(s => new StudentSearchExportRow(s.StudentCode, s.FullName,
                s.ClassRoom.Department.Name, s.ClassRoom.Cohort.Name, s.ClassRoom.ClassCode, s.Email))
            .ToListAsync(cancellationToken);
        var bytes = SearchResultsExcel.CreateStudents(rows);
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"KetQua_SinhVien_{timestamp}_UTC.xlsx");
    }

    private IQueryable<Student> FilteredStudents(string? search, int? departmentId, int? cohortId, int? classRoomId)
    {
        var query = db.Students.AsNoTracking().Include(s => s.ClassRoom)
            .ThenInclude(c => c.Department).Include(s => s.ClassRoom).ThenInclude(c => c.Cohort).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => PortalSearch.Contains(s.StudentCode, search) ||
                PortalSearch.Contains(s.FullName, search) || PortalSearch.Contains(s.Email, search));
        if (departmentId.HasValue) query = query.Where(s => s.ClassRoom.DepartmentId == departmentId.Value);
        if (cohortId.HasValue) query = query.Where(s => s.ClassRoom.CohortId == cohortId.Value);
        if (classRoomId.HasValue) query = query.Where(s => s.ClassRoomId == classRoomId.Value);
        return query;
    }

    private static string? NormalizeSearch(string? search)
    {
        var term = search?.Trim();
        if (term?.Length > 100) term = term[..100];
        return string.IsNullOrEmpty(term) ? null : term;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(int? classRoomId = null)
    {
        await PopulateClassesAsync(classRoomId);
        var classes = (IReadOnlyList<SelectListItem>)ViewData["ClassOptions"]!;
        var selected = classes.Any(x => x.Selected) ? classRoomId.GetValueOrDefault() : 0;
        return View(new Student { DateOfBirth = DateTime.Today.AddYears(-20), ClassRoomId = selected });
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        await ValidateStudentAsync(student);
        if (!ModelState.IsValid) { await PopulateClassesAsync(student.ClassRoomId); return View(student); }
        student.StudentCode = student.StudentCode.Trim();
        student.FullName = student.FullName.Trim();
        student.Email = string.IsNullOrWhiteSpace(student.Email) ? null : student.Email.Trim();
        db.Students.Add(student);
        await db.SaveChangesAsync();
        statistics.Invalidate();
        TempData["Success"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, int? classRoomId = null)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return NotFound();
        if (classRoomId is int newClassId && await db.ClassRooms.AnyAsync(c => c.Id == newClassId))
            student.ClassRoomId = newClassId;
        await PopulateClassesAsync(student.ClassRoomId);
        return View(student);
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        var existing = await db.Students.FindAsync(id);
        if (existing is null) return NotFound();
        await ValidateStudentAsync(student, id);
        if (!ModelState.IsValid) { await PopulateClassesAsync(student.ClassRoomId); return View(student); }
        existing.StudentCode = student.StudentCode.Trim();
        existing.FullName = student.FullName.Trim();
        existing.Email = string.IsNullOrWhiteSpace(student.Email) ? null : student.Email.Trim();
        existing.DateOfBirth = student.DateOfBirth;
        existing.Gender = student.Gender;
        existing.Phone = student.Phone;
        existing.Address = student.Address;
        existing.ClassRoomId = student.ClassRoomId;
        await db.SaveChangesAsync();
        statistics.Invalidate();
        TempData["Success"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.AsNoTracking().Include(s => s.ClassRoom)
            .ThenInclude(c => c.Department).Include(s => s.ClassRoom).ThenInclude(c => c.Cohort)
            .FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();
        // Xóa hồ sơ thì xóa luôn tài khoản sinh viên gắn kèm, tránh tài khoản "mồ côi" vẫn đăng nhập được.
        var linkedUser = student.UserId is null ? null : await userManager.FindByIdAsync(student.UserId);
        db.Students.Remove(student);
        await db.SaveChangesAsync();
        if (linkedUser is not null) await userManager.DeleteAsync(linkedUser);
        statistics.Invalidate();
        TempData["Success"] = "Đã xóa sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateStudentAsync(Student student, int id = 0)
    {
        if (!string.IsNullOrWhiteSpace(student.StudentCode))
        {
            var code = student.StudentCode.Trim();
            if (await db.Students.AnyAsync(s => s.StudentCode == code && s.Id != id))
                ModelState.AddModelError(nameof(student.StudentCode), "Mã sinh viên đã tồn tại.");
        }
        if (student.ClassRoomId > 0 && !await db.ClassRooms.AnyAsync(c => c.Id == student.ClassRoomId))
            ModelState.AddModelError(nameof(student.ClassRoomId), "Lớp được chọn không còn tồn tại.");
    }

    private async Task PopulateClassesAsync(int? selected = null)
    {
        var classes = await db.ClassRooms.AsNoTracking().Include(c => c.Department).Include(c => c.Cohort)
            .OrderBy(c => c.ClassCode).ToListAsync();
        var choices = classes.Select(c => new { c.Id, Label = $"{c.ClassCode} — {c.Department.Name} / {c.Cohort.Name}" });
        ViewData["ClassOptions"] = new SelectList(choices, "Id", "Label", selected).ToList();
    }
}
