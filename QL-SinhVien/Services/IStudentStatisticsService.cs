using QLSinhVien.Models.ViewModels;
namespace QLSinhVien.Services;

public interface IStudentStatisticsService
{
    Task<DashboardViewModel> GetDashboardAsync(CancellationToken cancellationToken = default);
    void Invalidate();
}
