using Microsoft.EntityFrameworkCore;
using EmployeeAnalyticsAPI.Data;
using EmployeeAnalyticsAPI.DTOs;

namespace EmployeeAnalyticsAPI.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ApplicationDbContext _context;

    public AnalyticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets the highest and lowest salary for each department along with employee count.
    /// Uses a single efficient LINQ query with grouping.
    /// </summary>
    public async Task<List<SalaryExtremeDto>> GetSalaryExtremesByDepartmentAsync()
    {
        try
        {
            var result = await _context.Departments
                .Select(d => new SalaryExtremeDto
                {
                    DepartmentName = d.Name,
                    EmployeeCount = d.Employees.Count
                })
                .AsNoTracking()
                .ToListAsync();

            foreach (var item in result)
            {
                var salaries = await _context.Salaries
                    .Where(s => s.Employee.Department.Name == item.DepartmentName && s.EffectiveTo == null)
                    .Select(s => s.Amount)
                    .ToListAsync();

                if (salaries.Any())
                {
                    item.HighestSalary = salaries.Max();
                    item.LowestSalary = salaries.Min();
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return new List<SalaryExtremeDto>();
        }
    }


    /// <summary>
    /// Gets the average salary across all current employees.
    /// Uses AsNoTracking for read-only efficiency.
    /// </summary>
    public async Task<AverageSalaryDto> GetAverageSalaryAsync()
    {
        var avgSalary = await _context.Salaries
            .Where(s => s.EffectiveTo == null)  // Only current salaries
            .AsNoTracking()
            .AverageAsync(s => (decimal?)s.Amount) ?? 0;

        return new AverageSalaryDto { AverageSalary = avgSalary };
    }

    /// <summary>
    /// Gets the department with the highest number of employees.
    /// Returns the top result after sorting by employee count.
    /// </summary>
    public async Task<TopDepartmentDto> GetTopDepartmentAsync()
    {
        return await _context.Departments
            .Select(d => new TopDepartmentDto
            {
                DepartmentName = d.Name,
                EmployeeCount = d.Employees.Count
            })
            .AsNoTracking()
            .OrderByDescending(d => d.EmployeeCount)
            .FirstAsync();
    }
}