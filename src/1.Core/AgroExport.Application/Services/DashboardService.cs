using AgroExport.Application.DTOs.Dashboard;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            return await _repository.GetSummaryAsync();
        }
    }
}
