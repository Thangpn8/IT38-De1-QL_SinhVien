using Microsoft.EntityFrameworkCore;
using QLSinhVien.Data;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Services;

/// <summary>One source of truth for the catalog list and its Excel export.</summary>
public sealed class CatalogSearchService(ApplicationDbContext db)
{
    public async Task<CatalogSearchResult?> SearchAsync(string kind, string? search, CancellationToken cancellationToken)
    {
        var term = (search ?? string.Empty).Trim();
        if (term.Length > 100) term = term[..100];
        switch (kind)
        {
            case "khoa":
            {
                var query = db.Departments.AsNoTracking();
                if (term.Length > 0) query = query.Where(x => PortalSearch.Contains(x.Code, term) || PortalSearch.Contains(x.Name, term));
                var rows = await query.OrderBy(x => x.Code)
                    .Select(x => new CatalogRow(x.Id, x.Code, x.Name, null, null, null, x.ClassRooms.Count)).ToListAsync(cancellationToken);
                return new(kind, "Khoa", term, rows);
            }
            case "khoahoc":
            {
                var query = db.Cohorts.AsNoTracking();
                if (term.Length > 0)
                {
                    if (int.TryParse(term, out var year))
                        query = query.Where(x => PortalSearch.Contains(x.Code, term) || PortalSearch.Contains(x.Name, term) || x.StartYear == year);
                    else query = query.Where(x => PortalSearch.Contains(x.Code, term) || PortalSearch.Contains(x.Name, term));
                }
                var rows = await query.OrderByDescending(x => x.StartYear).ThenBy(x => x.Code)
                    .Select(x => new CatalogRow(x.Id, x.Code, x.Name, x.StartYear, null, null, x.ClassRooms.Count)).ToListAsync(cancellationToken);
                return new(kind, "Khóa", term, rows);
            }
            case "lop":
            {
                var query = db.ClassRooms.AsNoTracking();
                if (term.Length > 0)
                    query = query.Where(x => PortalSearch.Contains(x.ClassCode, term) || PortalSearch.Contains(x.Name, term) ||
                        PortalSearch.Contains(x.Department.Name, term) || PortalSearch.Contains(x.Cohort.Name, term));
                var rows = await query.OrderBy(x => x.ClassCode)
                    .Select(x => new CatalogRow(x.Id, x.ClassCode, x.Name, null, x.Department.Name, x.Cohort.Name, x.Students.Count))
                    .ToListAsync(cancellationToken);
                return new(kind, "Lớp", term, rows);
            }
            default: return null;
        }
    }
}

public sealed record CatalogSearchResult(string Kind, string Label, string Search, IReadOnlyList<CatalogRow> Rows);
