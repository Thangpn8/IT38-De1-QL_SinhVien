namespace QLSinhVien.Models.ViewModels;

// Trang Tài khoản (Admin): danh sách tài khoản, lọc theo vai trò.
public class UserListViewModel
{
    public string? Role { get; set; }
    public IReadOnlyList<UserRowViewModel> Users { get; set; } = [];
}

public class UserRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } = [];
    public string? StudentCode { get; set; }
    public bool IsLocked { get; set; }
    public bool IsCurrentUser { get; set; }
}
