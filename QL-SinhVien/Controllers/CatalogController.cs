using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Models;
using QLSinhVien.Services;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class CatalogController(ApplicationDbContext db, IStudentStatisticsService statistics, CatalogSearchService catalogSearch) : Controller
{
    private static string? Label(string kind) => kind switch
    {
        "khoa" => "Khoa", "khoahoc" => "Khóa", "lop" => "Lớp", _ => null
    };

    [HttpGet]
    public async Task<IActionResult> Index(string kind = "khoa", string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await catalogSearch.SearchAsync(kind, search, cancellationToken);
        if (result is null) return NotFound();
        return View(new CatalogIndexViewModel
        {
            Kind = result.Kind,
            Label = result.Label,
            Rows = result.Rows,
            Search = result.Search
        });
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> ExportResults(string kind = "khoa", string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await catalogSearch.SearchAsync(kind, search, cancellationToken);
        if (result is null) return NotFound();
        var bytes = SearchResultsExcel.CreateCatalog(result.Kind, result.Label, result.Rows);
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"KetQua_{result.Label}_{timestamp}_UTC.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> Create(string kind, bool thenAddStudent = false, int? thenEditStudentId = null)
    {
        if (Label(kind) is null) return NotFound();
        SetStudentReturn(kind, thenAddStudent, thenEditStudentId);
        return await EditorAsync(kind, new CatalogInput { StartYear = kind == "khoahoc" ? DateTime.Today.Year : null });
    }

    [HttpPost]
    public async Task<IActionResult> Create(string kind, CatalogInput input,
        bool thenAddStudent = false, int? thenEditStudentId = null)
    {
        if (Label(kind) is null) return NotFound();
        SetStudentReturn(kind, thenAddStudent, thenEditStudentId);
        await ValidateAsync(kind, input);
        if (!ModelState.IsValid) return await EditorAsync(kind, input);
        var code = input.Code.Trim();
        var name = input.Name.Trim();
        ClassRoom? newClass = null;
        switch (kind)
        {
            case "khoa": db.Departments.Add(new Department { Code = code, Name = name }); break;
            case "khoahoc": db.Cohorts.Add(new Cohort { Code = code, Name = name, StartYear = input.StartYear!.Value }); break;
            case "lop":
                newClass = new ClassRoom { ClassCode = code, Name = name,
                    DepartmentId = input.DepartmentId!.Value, CohortId = input.CohortId!.Value };
                db.ClassRooms.Add(newClass);
                break;
        }
        if (!await TrySaveAsync("Không thể thêm mục. Mã có thể đã được sử dụng hoặc dữ liệu liên quan đã thay đổi."))
            return await EditorAsync(kind, input);
        if (newClass is not null && (thenAddStudent || thenEditStudentId is > 0))
        {
            statistics.Invalidate();
            TempData["Success"] = "Đã tạo lớp và chọn sẵn lớp mới trong biểu mẫu sinh viên.";
            if (thenEditStudentId is > 0 && await db.Students.AnyAsync(s => s.Id == thenEditStudentId.Value))
                return RedirectToAction("Edit", "Students", new { id = thenEditStudentId.Value, classRoomId = newClass.Id });
            return RedirectToAction("Create", "Students", new { classRoomId = newClass.Id });
        }
        return Done(kind, "Đã thêm mục mới.");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string kind, int id)
    {
        var entity = await FindAsync(kind, id);
        var input = ToInput(entity);
        return input is null ? NotFound() : await EditorAsync(kind, input, id);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string kind, int id, CatalogInput input)
    {
        var entity = await FindAsync(kind, id);
        if (entity is null) return NotFound();
        await ValidateAsync(kind, input, id);
        if (!ModelState.IsValid) return await EditorAsync(kind, input, id);
        var code = input.Code.Trim();
        var name = input.Name.Trim();
        switch (entity)
        {
            case Department d: d.Code = code; d.Name = name; break;
            case Cohort c: c.Code = code; c.Name = name; c.StartYear = input.StartYear!.Value; break;
            case ClassRoom l: l.ClassCode = code; l.Name = name;
                l.DepartmentId = input.DepartmentId!.Value; l.CohortId = input.CohortId!.Value; break;
        }
        if (!await TrySaveAsync("Không thể lưu. Mã có thể đã được sử dụng hoặc dữ liệu liên quan đã thay đổi."))
            return await EditorAsync(kind, input, id);
        return Done(kind, "Đã cập nhật mục.");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string kind, int id)
    {
        var input = ToInput(await FindAsync(kind, id));
        return input is null ? NotFound() : DeleteView(kind, id, input);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(string kind, int id)
    {
        var entity = await FindAsync(kind, id);
        var input = ToInput(entity);
        if (entity is null || input is null) return NotFound();
        var inUse = kind switch
        {
            "khoa" => await db.ClassRooms.AnyAsync(x => x.DepartmentId == id),
            "khoahoc" => await db.ClassRooms.AnyAsync(x => x.CohortId == id),
            _ => await db.Students.AnyAsync(x => x.ClassRoomId == id)
        };
        if (inUse)
        {
            ModelState.AddModelError(string.Empty, "Không thể xóa vì mục này đang có dữ liệu liên kết.");
            return DeleteView(kind, id, input);
        }
        db.Remove(entity);
        if (!await TrySaveAsync("Không thể xóa. Mục này có thể đã thay đổi hoặc đang được sử dụng."))
            return DeleteView(kind, id, input);
        return Done(kind, "Đã xóa mục.");
    }

    private async Task<object?> FindAsync(string kind, int id) => kind switch
    {
        "khoa" => await db.Departments.FindAsync(id),
        "khoahoc" => await db.Cohorts.FindAsync(id),
        "lop" => await db.ClassRooms.FindAsync(id),
        _ => null
    };

    private static CatalogInput? ToInput(object? entity) => entity switch
    {
        Department d => new CatalogInput { Code = d.Code, Name = d.Name },
        Cohort c => new CatalogInput { Code = c.Code, Name = c.Name, StartYear = c.StartYear },
        ClassRoom l => new CatalogInput { Code = l.ClassCode, Name = l.Name,
            DepartmentId = l.DepartmentId, CohortId = l.CohortId },
        _ => null
    };

    private async Task ValidateAsync(string kind, CatalogInput input, int id = 0)
    {
        var code = input.Code?.Trim();
        var codeLimit = kind == "lop" ? 30 : 20;
        var nameLimit = kind switch { "khoahoc" => 80, "lop" => 100, _ => 120 };
        if (code?.Length > codeLimit) ModelState.AddModelError(nameof(input.Code), $"Mã tối đa {codeLimit} ký tự.");
        if (input.Name?.Trim().Length > nameLimit) ModelState.AddModelError(nameof(input.Name), $"Tên tối đa {nameLimit} ký tự.");
        if (!string.IsNullOrWhiteSpace(code) && ModelState.IsValid)
        {
            var exists = kind switch
            {
                "khoa" => await db.Departments.AnyAsync(x => x.Id != id && x.Code == code),
                "khoahoc" => await db.Cohorts.AnyAsync(x => x.Id != id && x.Code == code),
                _ => await db.ClassRooms.AnyAsync(x => x.Id != id && x.ClassCode == code)
            };
            if (exists) ModelState.AddModelError(nameof(input.Code), "Mã này đã tồn tại.");
        }
        if (kind == "khoahoc" && !input.StartYear.HasValue)
            ModelState.AddModelError(nameof(input.StartYear), "Vui lòng nhập năm bắt đầu.");
        if (kind == "lop")
        {
            if (!input.DepartmentId.HasValue || !await db.Departments.AnyAsync(x => x.Id == input.DepartmentId.Value))
                ModelState.AddModelError(nameof(input.DepartmentId), "Vui lòng chọn khoa hợp lệ.");
            if (!input.CohortId.HasValue || !await db.Cohorts.AnyAsync(x => x.Id == input.CohortId.Value))
                ModelState.AddModelError(nameof(input.CohortId), "Vui lòng chọn khóa hợp lệ.");
        }
    }

    private void SetStudentReturn(string kind, bool thenAddStudent, int? thenEditStudentId)
    {
        if (kind != "lop") return;
        ViewData["ThenAddStudent"] = thenAddStudent;
        ViewData["ThenEditStudentId"] = thenEditStudentId;
    }

    private async Task<IActionResult> EditorAsync(string kind, CatalogInput input, int? id = null)
    {
        ViewData["Kind"] = kind;
        ViewData["Label"] = Label(kind);
        ViewData["Id"] = id;
        if (kind == "lop")
        {
            var departments = await db.Departments.AsNoTracking().OrderBy(x => x.Code)
                .Select(x => new { x.Id, Text = x.Code + " — " + x.Name }).ToListAsync();
            var cohorts = await db.Cohorts.AsNoTracking().OrderByDescending(x => x.StartYear)
                .Select(x => new { x.Id, Text = x.Code + " — " + x.Name }).ToListAsync();
            ViewData["Departments"] = new SelectList(departments, "Id", "Text", input.DepartmentId);
            ViewData["Cohorts"] = new SelectList(cohorts, "Id", "Text", input.CohortId);
            ViewData["MissingOptions"] = departments.Count == 0 || cohorts.Count == 0;
        }
        return View("Editor", input);
    }

    private IActionResult DeleteView(string kind, int id, CatalogInput input)
    {
        ViewData["Kind"] = kind;
        ViewData["Label"] = Label(kind);
        ViewData["Id"] = id;
        return View("Delete", input);
    }

    private async Task<bool> TrySaveAsync(string error)
    {
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            ModelState.AddModelError(string.Empty, error);
            return false;
        }
    }

    private IActionResult Done(string kind, string message)
    {
        statistics.Invalidate();
        TempData["Success"] = message;
        return RedirectToAction(nameof(Index), new { kind });
    }
}
