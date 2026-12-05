using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Models;

namespace QLSinhVien.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager, IConfiguration configuration, bool isDevelopment)
    {
        var databaseCreated = await db.Database.EnsureCreatedAsync();
        foreach (var role in new[] { "Admin", "Member" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        if (databaseCreated)
        {
            var departments = new[]
            {
                new Department { Code = "CNTT", Name = "Công nghệ thông tin" },
                new Department { Code = "QTKD", Name = "Quản trị kinh doanh" },
                new Department { Code = "KT", Name = "Kế toán" },
                new Department { Code = "NN", Name = "Ngôn ngữ Anh" }
            };
            var cohorts = Enumerable.Range(2022, 4)
                .Select(y => new Cohort { Code = $"K{y % 100}", Name = $"Khóa {y}", StartYear = y }).ToArray();
            db.Departments.AddRange(departments);
            db.Cohorts.AddRange(cohorts);
            await db.SaveChangesAsync();
            foreach (var dep in departments)
            foreach (var cohort in cohorts)
                db.ClassRooms.Add(new ClassRoom
                {
                    ClassCode = $"{dep.Code}-{cohort.Code}",
                    Name = $"{dep.Code} {cohort.Code}",
                    DepartmentId = dep.Id,
                    CohortId = cohort.Id
                });
            await db.SaveChangesAsync();
        }

        if (databaseCreated)
        {
            var classes = await db.ClassRooms.OrderBy(c => c.Id).ToListAsync();
            var firstNames = new[] { "Nguyễn Minh", "Trần Gia", "Lê Hoàng", "Phạm Ngọc", "Võ Thanh", "Đặng Hải", "Bùi Khánh", "Đỗ Anh", "Hoàng Mai", "Phan Tuấn" };
            var lastNames = new[] { "An", "Bình", "Chi", "Dũng", "Giang", "Hà", "Khôi", "Lan", "Minh", "Nam", "Phúc", "Quỳnh", "Sơn", "Trang", "Vy" };
            for (var i = 1; i <= 32; i++)
            {
                var n = i - 1;
                db.Students.Add(new Student
                {
                    StudentCode = $"SV{2022 + n % 4}{i:000}",
                    FullName = $"{firstNames[n % firstNames.Length]} {lastNames[(n * 7) % lastNames.Length]}",
                    DateOfBirth = new DateTime(2002 + n % 5, 1 + n % 12, 1 + (n * 3) % 27),
                    Gender = n % 2 == 0 ? "Nam" : "Nữ",
                    Email = $"student{i:00}@abc.edu",
                    Phone = $"+84000000{i:03}",
                    Address = "Địa chỉ dữ liệu mẫu",
                    ClassRoomId = classes[n % classes.Count].Id
                });
            }
            await db.SaveChangesAsync();
        }

        if (!isDevelopment) return;
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        // Never promote an existing account just because its email matches the seed settings.
        if (await userManager.FindByEmailAsync(email) is not null) return;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var admin = new ApplicationUser { UserName = email, Email = email, FullName = "Quản trị viên demo", EmailConfirmed = true };
        var create = await userManager.CreateAsync(admin, password);
        if (!create.Succeeded)
            throw new InvalidOperationException("Không thể tạo tài khoản demo: " + string.Join("; ", create.Errors.Select(e => e.Description)));
        var assign = await userManager.AddToRoleAsync(admin, "Admin");
        if (!assign.Succeeded)
            throw new InvalidOperationException("Không thể cấp quyền cho tài khoản demo: " + string.Join("; ", assign.Errors.Select(e => e.Description)));
        await transaction.CommitAsync();
    }
}
