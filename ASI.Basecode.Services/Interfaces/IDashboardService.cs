using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IDashboardService
    {
        DashboardViewModel GetDashboardData(int topN = 5, int trendMonths = 6);
    }
}
