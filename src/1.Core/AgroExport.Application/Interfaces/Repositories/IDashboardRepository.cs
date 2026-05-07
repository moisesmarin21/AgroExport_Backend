using AgroExport.Application.DTOs.Dashboard;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetSummaryAsync();
    }
}
