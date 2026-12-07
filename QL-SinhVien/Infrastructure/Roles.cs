namespace QLSinhVien.Infrastructure;

/// <summary>Tên các vai trò dùng chung cho [Authorize], seeder và giao diện.</summary>
public static class Roles
{
    /// <summary>Quản trị viên: toàn quyền, quản lý danh mục và tài khoản.</summary>
    public const string Admin = "Admin";
    /// <summary>Giáo vụ: quản lý hồ sơ sinh viên, xem báo cáo.</summary>
    public const string Staff = "GiaoVu";
    /// <summary>Sinh viên: tài khoản gắn với đúng một hồ sơ sinh viên.</summary>
    public const string Student = "SinhVien";

    /// <summary>Dùng trong [Authorize(Roles = Roles.Management)] cho các trang quản lý.</summary>
    public const string Management = Admin + "," + Staff;

    public static readonly string[] All = [Admin, Staff, Student];

    public static string DisplayName(string role) => role switch
    {
        Admin => "Quản trị viên",
        Staff => "Giáo vụ",
        Student => "Sinh viên",
        _ => role
    };
}
