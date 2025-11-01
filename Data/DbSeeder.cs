using EmployeeAnalyticsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAnalyticsAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if data already exists
        if (await context.Departments.AnyAsync())
            return;

        // Create departments
        var departments = new[]
        {
            new Department { Name = "Engineering" },
            new Department { Name = "Sales" },
            new Department { Name = "HR" },
            new Department { Name = "Finance" },
            new Department { Name = "Marketing" },
            new Department { Name = "Operations" }
        };

        await context.Departments.AddRangeAsync(departments);
        await context.SaveChangesAsync();

        var employees = new List<Employee>();
        var salaries = new List<Salary>();
        var random = new Random(42);

        // Distribution: Engineering (2000), Sales (1500), HR (800), Finance (1200), Marketing (1000), Operations (1500)
        var departmentDistribution = new[] { 2000, 1500, 800, 1200, 1000, 1500 };

        // Salary ranges by department
        var salaryRanges = new[]
        {
            (70000m, 150000m),    // Engineering
            (40000m, 100000m),    // Sales
            (50000m, 90000m),     // HR
            (60000m, 130000m),    // Finance
            (45000m, 95000m),     // Marketing
            (55000m, 110000m)     // Operations
        };

        var firstNames = new[]
        {
            "John", "Jane", "Michael", "Sarah", "Robert", "Emily", "David", "Lisa",
            "James", "Jennifer", "William", "Mary", "Richard", "Patricia", "Thomas", "Linda"
        };

        var lastNames = new[]
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
            "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas"
        };

        int employeeId = 1;

        // Generate employees for each department
        for (int deptIdx = 0; deptIdx < departments.Length; deptIdx++)
        {
            for (int i = 0; i < departmentDistribution[deptIdx]; i++)
            {
                var employee = new Employee
                {
                    FirstName = firstNames[random.Next(firstNames.Length)],
                    LastName = lastNames[random.Next(lastNames.Length)],
                    HireDate = DateTime.Now.AddDays(-random.Next(1, 3650)),
                    DepartmentId = departments[deptIdx].Id
                };
                employees.Add(employee);

                // Create salary for employee
                var (minSalary, maxSalary) = salaryRanges[deptIdx];
                var salaryAmount = minSalary + (decimal)random.Next(0, (int)(maxSalary - minSalary));

                var salary = new Salary
                {
                    EmployeeId = employeeId,
                    Amount = salaryAmount,
                    EffectiveFrom = DateTime.Now.AddYears(-1),
                    EffectiveTo = null  // Current salary
                };
                salaries.Add(salary);
                employeeId++;
            }
        }

        await context.Employees.AddRangeAsync(employees);
        await context.SaveChangesAsync();

        await context.Salaries.AddRangeAsync(salaries);
        await context.SaveChangesAsync();
    }
}