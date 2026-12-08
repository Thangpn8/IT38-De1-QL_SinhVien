using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;

namespace QLSinhVien.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager, IConfiguration configuration, bool isDevelopment)
    {
        var databaseCreated = await db.Database.EnsureCreatedAsync();
        foreach (var role in Roles.All)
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
            var classes = await db.ClassRooms.Include(c => c.Cohort).OrderBy(c => c.Id).ToListAsync();
            var firstNames = new[] { "Nguyễn Minh", "Trần Gia", "Lê Hoàng", "Phạm Ngọc", "Võ Thanh", "Đặng Hải", "Bùi Khánh", "Đỗ Anh", "Hoàng Mai", "Phan Tuấn" };
            var lastNames = new[] { "An", "Bình", "Chi", "Dũng", "Giang", "Hà", "Khôi", "Lan", "Minh", "Nam", "Phúc", "Quỳnh", "Sơn", "Trang", "Vy" };
            for (var i = 1; i <= 32; i++)
            {
                var n = i - 1;
                var classRoom = classes[n % classes.Count];
                // Ngày sinh khớp khóa học: vào trường năm 18 hoặc 19 tuổi, luôn hợp lệ với [BirthDate(16, 70)].
                var birthYear = classRoom.Cohort.StartYear - 18 - n % 2;
                db.Students.Add(new Student
                {
                    StudentCode = $"SV{2022 + n % 4}{i:000}",
                    FullName = $"{firstNames[n % firstNames.Length]} {lastNames[(n * 7) % lastNames.Length]}",
                    DateOfBirth = new DateTime(birthYear, 1 + n % 12, 1 + (n * 3) % 27),
                    Gender = n % 2 == 0 ? "Nam" : "Nữ",
                    Email = $"student{i:00}@abc.edu",
                    Phone = $"+84000000{i:03}",
                    Address = "Địa chỉ dữ liệu mẫu",
                    ClassRoomId = classRoom.Id
                });
            }
            await db.SaveChangesAsync();
        }

        if (!isDevelopment) return;
        await SeedAccountAsync(db, userManager, configuration.GetSection("SeedAdmin"), "Quản trị viên demo", Roles.Admin);
        await SeedAccountAsync(db, userManager, configuration.GetSection("SeedStaff"), "Giáo vụ demo", Roles.Staff);

        // Tài khoản sinh viên demo gắn với hồ sơ đầu tiên chưa có tài khoản.
        var student = await db.Students.OrderBy(s => s.Id).FirstOrDefaultAsync(s => s.UserId == null);
        if (student is not null)
        {
            var user = await SeedAccountAsync(db, userManager, configuration.GetSection("SeedStudent"), student.FullName, Roles.Student);
            if (user is not null)
            {
                student.UserId = user.Id;
                await db.SaveChangesAsync();
            }
        }
    }

    /// <summary>Tạo một tài khoản demo theo cấu hình (Email, Password). Trả về null nếu thiếu cấu hình hoặc email đã tồn tại.</summary>
    private static async Task<ApplicationUser?> SeedAccountAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        IConfigurationSection settings, string fullName, string role)
    {
        var email = settings["Email"];
        var password = settings["Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return null;

        // Never promote an existing account just because its email matches the seed settings.
        if (await userManager.FindByEmailAsync(email) is not null) return null;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
        var create = await userManager.CreateAsync(user, password);
        if (!create.Succeeded)
            throw new InvalidOperationException("Không thể tạo tài khoản demo: " + string.Join("; ", create.Errors.Select(e => e.Description)));
        var assign = await userManager.AddToRoleAsync(user, role);
        if (!assign.Succeeded)
            throw new InvalidOperationException("Không thể cấp quyền cho tài khoản demo: " + string.Join("; ", assign.Errors.Select(e => e.Description)));
        await transaction.CommitAsync();
        return user;
    }
}
