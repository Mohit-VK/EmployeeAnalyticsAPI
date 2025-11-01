using Microsoft.AspNetCore.Mvc;
using EmployeeAnalyticsAPI.Services;

namespace EmployeeAnalyticsAPI.Controllers;

/// <summary>
/// Analytics controller providing employee salary and department statistics.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Get salary extremes (highest and lowest) for each department.
    /// </summary>
    /// <returns>List of departments with salary extremes and employee count</returns>
    [HttpGet("salary-extremes")]
    public async Task<IActionResult> GetSalaryExtremes()
    {
        var result = await _analyticsService.GetSalaryExtremesByDepartmentAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get the average salary across all employees.
    /// </summary>
    /// <returns>Average salary value</returns>
    [HttpGet("average-salary")]
    public async Task<IActionResult> GetAverageSalary()
    {
        var result = await _analyticsService.GetAverageSalaryAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get the department with the most employees.
    /// </summary>
    /// <returns>Department name and employee count</returns>
    [HttpGet("top-department")]
    public async Task<IActionResult> GetTopDepartment()
    {
        var result = await _analyticsService.GetTopDepartmentAsync();
        return Ok(result);
    }
}