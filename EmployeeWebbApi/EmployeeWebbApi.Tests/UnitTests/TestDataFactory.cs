using Bogus;
using MesClasses.Models;

namespace EmployeeWebbApi.Tests.UnitTests;

/// <summary>
/// Factory pour générer des données de test réalistes
/// Utilise Bogus pour créer des données cohérentes
/// </summary>
public static class TestDataFactory
{
    private static readonly Faker<Employee> _employeeFaker = new Faker<Employee>()
        .RuleFor(e => e.EmployeeId, f => f.IndexFaker)
        .RuleFor(e => e.FirstName, f => f.Name.FirstName())
        .RuleFor(e => e.LastName, f => f.Name.LastName())
        .RuleFor(e => e.Email, (f, e) => f.Internet.Email(e.FirstName, e.LastName))
        .RuleFor(e => e.PhoneNumber, f => f.Phone.PhoneNumber())
        .RuleFor(e => e.HireDate, f => f.Date.Past(5))
        .RuleFor(e => e.JobTitle, f => f.Name.JobTitle())
        .RuleFor(e => e.DepartmentId, f => f.Random.Int(1, 5))
        .RuleFor(e => e.Salary, f => f.Random.Decimal(30000, 150000))
        .RuleFor(e => e.Status, f => f.PickRandom("Active", "Inactive"))
        .RuleFor(e => e.IsDeleted, f => false)
        .RuleFor(e => e.Gender, f => f.PickRandom("Male", "Female"));

    public static Employee GenerateEmployee()
    {
        return _employeeFaker.Generate();
    }

    public static List<Employee> GenerateEmployees(int count)
    {
        return _employeeFaker.Generate(count);
    }

    public static Employee CreateAdminEmployee()
    {
        return new Employee
        {
            EmployeeId = 1,
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@hrms.com",
            DepartmentId = 1,
            JobTitle = "System Administrator",
            HireDate = DateTime.Now.AddYears(-5),
            Salary = 100000,
            Status = "Active",
            IsDeleted = false
        };
    }

    public static Employee CreateManagerEmployee(int departmentId = 1)
    {
        return new Employee
        {
            EmployeeId = 2,
            FirstName = "Manager",
            LastName = "User",
            Email = "manager@hrms.com",
            DepartmentId = departmentId,
            JobTitle = "Department Manager",
            HireDate = DateTime.Now.AddYears(-3),
            Salary = 80000,
            Status = "Active",
            IsDeleted = false
        };
    }

    public static Employee CreateRegularEmployee(int departmentId = 1)
    {
        return new Employee
        {
            EmployeeId = 3,
            FirstName = "Employee",
            LastName = "User",
            Email = "employee@hrms.com",
            DepartmentId = departmentId,
            JobTitle = "Software Developer",
            HireDate = DateTime.Now.AddYears(-1),
            Salary = 60000,
            Status = "Active",
            IsDeleted = false
        };
    }
}
