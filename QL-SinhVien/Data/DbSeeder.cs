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

        await SeedExamStudentsAsync(db);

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

    private sealed record ExamStudentSeed(string StudentCode, string FullName, DateTime DateOfBirth, string ClassCode, string Account);

    /// <summary>
    /// Bổ sung danh sách 88 sinh viên duy nhất từ danh sách thi vấn đáp (đều thuộc Khoa CNTT, Khóa 21).
    /// Chạy idempotent: chỉ thêm khóa, lớp, sinh viên chưa tồn tại.
    /// </summary>
    private static async Task SeedExamStudentsAsync(ApplicationDbContext db)
    {
        var cntt = await db.Departments.FirstOrDefaultAsync(d => d.Code == "CNTT");
        if (cntt is null)
        {
            cntt = new Department { Code = "CNTT", Name = "Công nghệ thông tin" };
            db.Departments.Add(cntt);
            await db.SaveChangesAsync();
        }

        var k21 = await db.Cohorts.FirstOrDefaultAsync(c => c.Code == "K21");
        if (k21 is null)
        {
            k21 = new Cohort { Code = "K21", Name = "Khóa 21", StartYear = 2021 };
            db.Cohorts.Add(k21);
            await db.SaveChangesAsync();
        }

        ExamStudentSeed[] examStudents =
        [
            new("22C4202H1764", "Đinh Đặng Quốc Trường", new(1993, 7, 24), "BDNVT417", "truongddq"),
            new("23C4202H3852", "Lê Bảo Long", new(1997, 5, 19), "BDNVT421", "longlb"),
            new("24C4202H1010", "Kim Thị Mỹ Linh", new(2001, 10, 28), "BDNVT521", "linhktm002"),
            new("24C4202H2430", "Phan Ngọc Mai", new(1994, 8, 9), "BDNVT521", "maipn005"),
            new("24C4202H3573", "Mai Lê Như Ngọc", new(1993, 2, 18), "BDNVT521", "ngocmln"),
            new("24C4202H1686", "Nguyễn Đặng Thị Quế Trang", new(1988, 11, 13), "BDNVT521", "trangndtq"),
            new("24C4202H1014", "Nguyễn Duy Anh", new(1992, 11, 16), "BDNVT621", "anhnd036"),
            new("24C4202H2427", "Phan Thị Vĩnh An", new(2005, 7, 13), "BDNVT621", "anptv"),
            new("24C4202H3158", "Nguyễn Phúc Nguyên Bảo", new(2001, 12, 20), "BDNVT621", "baonpn"),
            new("24C4102H3175", "Huỳnh Thị Kim Cúc", new(1982, 7, 16), "ADNVT421", "cuchtk003"),
            new("24C4202H3164", "Trương Đức Chính", new(1996, 8, 1), "BDNVT621", "chinhtd003"),
            new("24C4202H3572", "Nguyễn Mạnh Cường", new(2003, 5, 11), "BDNVT621", "cuongnm024"),
            new("24C4202H1017", "Phạm Trúc Đan", new(2005, 7, 4), "BDNVT621", "danpt002"),
            new("24C4202H1688", "Đào Tấn Đạt", new(1998, 11, 16), "BDNVT621", "datdt012"),
            new("24C4202H1011", "Nguyễn Văn Đạt", new(1996, 7, 17), "BDNVT621", "datnv014"),
            new("24C4202H1015", "Nguyễn Thanh Điệp", new(1991, 4, 11), "BDNVT621", "diepnt008"),
            new("24C4202H4355", "Phan Thị Hiền Duyên", new(1993, 1, 14), "BDNVT621", "duyenpth004"),
            new("24C4202H3575", "Trần Ngọc Giang", new(1989, 10, 18), "BDNVT621", "giangtn003"),
            new("24C4702H4394", "Bùi Vân Anh", new(1982, 4, 18), "NDNVT321", "anhbv008"),
            new("24C4702H4041", "Đỗ Thị Hằng Ni", new(1991, 1, 9), "NDNVT321", "nidth"),
            new("24C4202H2425", "Nông Thị Hạnh", new(1995, 9, 12), "BDNVT621", "hanhnt065"),
            new("24C4202H4357", "Nguyễn Thị Mỹ Hạnh", new(2005, 11, 24), "BDNVT621", "hanhntm017"),
            new("24C4202H1012", "Trịnh Ngọc Hảo", new(1998, 4, 13), "BDNVT621", "haotn003"),
            new("24C4202H4360", "Nguyễn Hoàng Hiệp", new(1996, 11, 25), "BDNVT621", "hiepnh012"),
            new("24C4202H2414", "Nguyễn Anh Hòa", new(2002, 2, 27), "BDNVT621", "hoana"),
            new("24C4202H1013", "Đặng Thị Thanh Hương", new(1995, 6, 6), "BDNVT621", "huongdtt028"),
            new("24C4202H4354", "Nguyễn Thị Mỹ Huyền", new(2002, 11, 15), "BDNVT621", "huyenntm003"),
            new("24C4202H3581", "Đặng Duy Khánh", new(1999, 9, 23), "BDNVT621", "khanhdd010"),
            new("24C4202H4359", "Nguyễn Thị Lắm", new(1991, 6, 6), "BDNVT621", "lamnt033"),
            new("24C4702H1030", "Trần Thái Nghĩa", new(2001, 3, 25), "NDNVT421", "nghiatt008"),
            new("24C4702H1713", "Cao Diệu Ái", new(1997, 12, 27), "NDNVT621", "aicd"),
            new("24C4702H1711", "Vương Thị Kim Chi", new(1999, 10, 3), "NDNVT621", "chivtk003"),
            new("24C4702H1032", "Phạm Huyền Minh Dương", new(2002, 4, 10), "NDNVT621", "duongphm"),
            new("24C4702H1714", "Đoàn Thiều Quỳnh Giao", new(2000, 8, 26), "NDNVT621", "giaodtq"),
            new("24C1002H3650", "Lê Việt Hoàn", new(2002, 8, 29), "CDNVT421", "hoanlv007"),
            new("24C1002H1674", "Phan Thị Quyên", new(1998, 6, 20), "CDNVT421", "quyenpt011"),
            new("24C4202H0260", "Nguyễn Văn Lâm", new(1997, 9, 3), "BDNVT621", "lamnv007"),
            new("24C4202H4358", "Chiêu Ái Lê", new(1982, 10, 6), "BDNVT621", "leca"),
            new("24C4202H1689", "Lê Quang Linh", new(2000, 6, 10), "BDNVT621", "linhlq004"),
            new("24C4202H2429", "Ngô Hà Phương Linh", new(1993, 7, 19), "BDNVT621", "linhnhp002"),
            new("24C4202H3988", "Nguyễn Thị Hồng Loan", new(1991, 4, 20), "BDNVT621", "loannth010"),
            new("24C4202H2423", "Nguyễn Thị Ngọc Mỹ", new(2002, 9, 7), "BDNVT621", "myntn002"),
            new("24C4202H1018", "Nguyễn Thành Nam", new(1994, 12, 27), "BDNVT621", "namnt026"),
            new("24C4202H1020", "Phan Thị Kim Ngân", new(2003, 8, 13), "BDNVT621", "nganptk005"),
            new("24C4202H1021", "Phan Thị Xuân Ngân", new(1990, 10, 27), "BDNVT621", "nganptx002"),
            new("24C4702H1718", "Đào Mỹ Huyền", new(2000, 5, 8), "NDNVT621", "huyendm002"),
            new("24C4702H3656", "Quách Thị Mỹ Huyền", new(1999, 2, 20), "NDNVT621", "huyenqtm"),
            new("24C4702H3655", "Đỗ Hoàng Phúc", new(1993, 10, 5), "NDNVT621", "phucdh005"),
            new("24C4702H1715", "Đặng Lưu Hồng Phước", new(1989, 12, 16), "NDNVT621", "phuocdlh"),
            new("24C4702H2438", "Nguyễn Lý Nhựt Thiên", new(2000, 12, 24), "NDNVT621", "thiennln"),
            new("24C4202H4361", "Mạc Tố Nghi", new(1983, 9, 7), "BDNVT621", "nghimt"),
            new("24C4202H2421", "Trịnh Khánh Ngọc", new(2004, 8, 12), "BDNVT621", "ngoctk002"),
            new("24C4202H4356", "Đàm Thảo Nhi", new(2001, 11, 13), "BDNVT621", "nhidt003"),
            new("24C4202H3170", "Tạ Huỳnh Như", new(1995, 2, 7), "BDNVT621", "nhuth002"),
            new("24C4202H1016", "Nguyễn Thị Mỹ Nương", new(2000, 10, 10), "BDNVT621", "nuongntm002"),
            new("24C4202H1692", "Đỗ Quang Sang", new(1999, 6, 22), "BDNVT621", "sangdq"),
            new("24C4202H1697", "Lê Hoàng Thi", new(2000, 8, 4), "BDNVT621", "thilh003"),
            new("24C4202H3989", "Nguyễn Phúc Thịnh", new(2005, 1, 20), "BDNVT621", "thinhnp003"),
            new("24C1002H2401", "Lưu Bảo Quốc", new(1994, 12, 8), "CDNVT521", "quoclb"),
            new("24C1002H2404", "Đỗ Ngọc Hải", new(1993, 2, 18), "CDNVT621", "haidn005"),
            new("24C1002H1675", "Nguyễn Mai Hoàng Vũ", new(1995, 1, 1), "CDNVT621", "vunmh"),
            new("24C1002H2403", "Lê Nha Trang", new(1998, 1, 18), "CDNVT621", "trangln003"),
            new("24C1002H0966", "Nguyễn Thị Vân", new(2001, 6, 6), "CDNVT521", "vannt056"),
            new("24C4202H2426", "Nguyễn Mỹ Trân", new(1999, 10, 20), "BDNVT621", "trannm"),
            new("24C4202H3577", "Vũ Minh Triệu", new(1989, 3, 3), "BDNVT621", "trieuvm002"),
            new("24C4202H3567", "Nguyễn Thụy Hoàng Trinh", new(1997, 5, 3), "BDNVT621", "trinhnth004"),
            new("24C4202H1696", "Hoà Thị Xuyên", new(2001, 1, 20), "BDNVT621", "xuyenht002"),
            new("22C7102H1781", "Đoàn Thị Hồng Vân", new(1998, 10, 26), "FDNVT617", "vandth006"),
            new("24C1002H3642", "Đặng Chí Luận", new(1987, 12, 4), "CDNVT521", "luandc"),
            new("24C1002H0970", "Thái Phúc Toàn", new(1982, 3, 21), "CDNVT521", "toantp"),
            new("24C1002H3645", "Nguyễn Phi Sơn", new(1995, 6, 13), "CDNVT621", "sonnp003"),
            new("24C1002H2399", "Hoàng Đại Thanh", new(1994, 10, 20), "CDNVT621", "thanhhd005"),
            new("24C1002H1680", "Trần Việt Thanh", new(1979, 1, 3), "CDNVT621", "thanhtv020"),
            new("24C1002H3649", "Nguyễn Mạnh Tiến", new(1995, 10, 30), "CDNVT621", "tiennm013"),
            new("24C1002H2397", "Nguyễn Thị Kiều Tiên", new(2000, 11, 28), "CDNVT621", "tienntk005"),
            new("24C1002H3250", "Nguyễn Thuỳ Trang", new(1993, 3, 8), "CDNVT621", "trangnt131"),
            new("24C1002H3644", "Nguyễn Hoàng Lê Công", new(1998, 3, 29), "CDNVT621", "congnhl"),
            new("24C1002H3647", "Trà Hữu Minh", new(2001, 7, 11), "CDNVT621", "minhth006"),
            new("22C4102H3538", "Trình Dì Phùng", new(1995, 4, 21), "ADNVT321", "phungtd"),
            new("24C1002H4348", "Ông Tấn Phát", new(1982, 11, 20), "CDNVT521", "phatot"),
            new("24C1002H3252", "Phạm Tấn Dăng", new(1987, 10, 26), "CDNVT621", "dangpt003"),
            new("24C1002H3652", "Phạm Ngọc Thắng", new(1990, 10, 8), "CDNVT621", "thangpn004"),
            new("24C1002H3253", "Nguyễn Văn Đức", new(1997, 11, 20), "CDNVT621", "ducnv035"),
            new("24C1002H0965", "Vũ Đức Hoàn", new(1995, 8, 29), "CDNVT621", "hoanvd"),
            new("24C1002H3249", "Phạm Khắc Huy", new(2000, 1, 1), "CDNVT621", "huypk002"),
            new("24C1002H0971", "Phạm Thị Linh", new(1985, 2, 16), "CDNVT621", "linhpt032"),
            new("24C1002H3976", "Kiều Tuấn Minh", new(1991, 1, 27), "CDNVT621", "minhkt004"),
            new("24C1002H3245", "Nguyễn Ngọc", new(1994, 7, 7), "CDNVT621", "ngocn002")
        ];

        var classCodes = examStudents.Select(s => s.ClassCode).Distinct().ToList();
        var existingClasses = await db.ClassRooms
            .Where(c => classCodes.Contains(c.ClassCode))
            .ToDictionaryAsync(c => c.ClassCode);

        var addedClasses = false;
        foreach (var classCode in classCodes)
        {
            if (existingClasses.ContainsKey(classCode)) continue;
            var newClass = new ClassRoom
            {
                ClassCode = classCode,
                Name = classCode,
                DepartmentId = cntt.Id,
                CohortId = k21.Id
            };
            db.ClassRooms.Add(newClass);
            existingClasses[classCode] = newClass;
            addedClasses = true;
        }
        if (addedClasses) await db.SaveChangesAsync();

        var existingCodes = (await db.Students.Select(s => s.StudentCode).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var addedStudents = false;
        for (var i = 0; i < examStudents.Length; i++)
        {
            var item = examStudents[i];
            if (existingCodes.Contains(item.StudentCode)) continue;
            db.Students.Add(new Student
            {
                StudentCode = item.StudentCode,
                FullName = item.FullName,
                DateOfBirth = item.DateOfBirth,
                Email = $"{item.Account}@abc.edu",
                Phone = $"+84901000{i + 1:000}",
                Address = "TP. Hồ Chí Minh",
                ClassRoomId = existingClasses[item.ClassCode].Id
            });
            existingCodes.Add(item.StudentCode);
            addedStudents = true;
        }
        if (addedStudents) await db.SaveChangesAsync();
    }
}
