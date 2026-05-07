using AgroExport.Application.DTOs.Dashboard;
using System.Threading.Tasks;

namespace AgroExport.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();
    }
}
