using EmployeeAnalyticsAPI.DTOs;

namespace EmployeeAnalyticsAPI.Services;

public interface IAnalyticsService
{
    Task<List<SalaryExtremeDto>> GetSalaryExtremesByDepartmentAsync();
    Task<AverageSalaryDto> GetAverageSalaryAsync();
    Task<TopDepartmentDto> GetTopDepartmentAsync();
}