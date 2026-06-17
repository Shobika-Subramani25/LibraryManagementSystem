using LibraryManagementSystem.DTOs.Dashboard;

namespace LibraryManagementSystem.Services.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    }
}