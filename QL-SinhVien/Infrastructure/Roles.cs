namespace QLSinhVien.Infrastructure;

/// <summary>Tên các vai trò dùng chung cho [Authorize], seeder và giao diện.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
    /// <summary>Sinh viên: tài khoản gắn với đúng một hồ sơ sinh viên.</summary>
    public const string Student = "SinhVien";

    public static readonly string[] All = [Admin, Member, Student];
}
