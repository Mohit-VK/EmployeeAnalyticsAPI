namespace EmployeeAnalyticsAPI.Models;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
    public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
}