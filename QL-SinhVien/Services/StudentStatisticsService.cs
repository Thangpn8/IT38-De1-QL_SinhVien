using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using QLSinhVien.Data;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Services;

public class StudentStatisticsService(ApplicationDbContext db, IMemoryCache cache) : IStudentStatisticsService
{
    private const string CacheKey = "student-portal:dashboard:v1";

    public async Task<DashboardViewModel> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(CacheKey, out DashboardViewModel? cached) && cached is not null) return cached;
        var byDepartment = await db.Departments.AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentStatisticViewModel
            {
                DepartmentName = d.Name,
                StudentCount = d.ClassRooms.SelectMany(c => c.Students).Count()
            }).ToListAsync(cancellationToken);
        var model = new DashboardViewModel
        {
            TotalStudents = await db.Students.CountAsync(cancellationToken),
            TotalDepartments = await db.Departments.CountAsync(cancellationToken),
            TotalClasses = await db.ClassRooms.CountAsync(cancellationToken),
            TotalMembers = await db.Users.CountAsync(cancellationToken),
            ByDepartment = byDepartment
        };
        cache.Set(CacheKey, model, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
            SlidingExpiration = TimeSpan.FromSeconds(30)
        });
        return model;
    }

    public void Invalidate() => cache.Remove(CacheKey);
}
