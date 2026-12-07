using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private static (ApplicationContext Context, Repository Repository, CEFactory Factory) CreateEnvironment()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        return (context, repository, factory);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var company = new Company("Test", 1);
        context.Companies.Add(company);

        // Act
        var result = repository.AddEmployee("Ivan", company);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesLinkedEmployee()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;

        // Act
        var employee = repository.AddEmployee("Ivan", company!);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company!.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesLinkedEmployee()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;

        // Act
        var employee = repository.AddEmployee("Petrov", company!.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company!.Employees);
    }

    [Fact]
    public void AddMultipleEmployees_AssignsSequentialIdsInsideCompany()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;

        // Act
        var first = repository.AddEmployee("Ivan", company!);
        var second = repository.AddEmployee("Petrov", company!);

        // Assert
        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(new[] { 1, 2 }, new[] { first.Id, second.Id });
    }

    [Fact]
    public void GetEmployees_ReturnsAllCompanyEmployees()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        repository.AddEmployee("Ivan", company!);
        repository.AddEmployee("Petrov", company!);

        // Act
        var employees = repository.GetEmployees(company!).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_ById_ReturnsEmployee()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        var employee = repository.AddEmployee("Ivan", company!);

        // Act
        var result = repository.GetEmployee(employee!.Id, company!.Id);

        // Assert
        Assert.Same(employee, result);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int employeeId, int companyId)
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        repository.AddEmployee("Ivan", company!);

        // Act
        var result = repository.GetEmployee(employeeId, companyId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ChangesNameAndKeepsId()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        var employee = repository.AddEmployee("Ivan", company!);
        var update = new Employee("Petrov", employee!.Id, company!);

        // Act
        var result = repository.UpdateEmployee(update, company!);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Petrov", result.Name);
        Assert.Equal(employee.Id, result.Id);
    }

    [Fact]
    public void AddEmployees_ReplacesCompanyEmployeeCollection()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        repository.AddEmployee("Old", company);
        var employees = new List<Employee>
        {
            new("First", 1, company),
            new("Second", 2, company)
        };

        // Act
        var count = repository.AddEmployees(employees, company);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
        Assert.DoesNotContain(company.Employees, e => e.Name == "Old");
    }

    [Fact]
    public void RemoveEmployee_RemovesEmployeeFromCompany()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        var employee = repository.AddEmployee("Ivan", company!);

        // Act
        repository.RemoveEmployee(employee!, company!);

        // Assert
        Assert.DoesNotContain(employee, company!.Employees);
        Assert.Null(repository.GetEmployee(employee!.Id, company.Id));
    }
}
