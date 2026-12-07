using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repository = new Repository(context);

        // Act
        var result = repository.AddCompany("Test");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyAndAddsToContext()
    {
        // Arrange
        var (context, repository, _) = CreateEnvironment();

        // Act
        var result = repository.AddCompany("Test");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddCompanies_AssignsSequentialIds()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();

        // Act
        var first = repository.AddCompany("First");
        var second = repository.AddCompany("Second");
        var third = repository.AddCompany("Third");

        // Assert
        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotNull(third);
        Assert.Equal(new[] { 1, 2, 3 }, new[] { first.Id, second.Id, third.Id });
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        repository.AddCompany("First");
        repository.AddCompany("Second");

        // Act
        var companies = repository.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(companies);
        Assert.Equal(2, companies.Count);
    }

    [Fact]
    public void GetCompany_ById_ReturnsSameCompany()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;

        // Act
        var result = repository.GetCompany(company!.Id);

        // Assert
        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int id)
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        repository.AddCompany("Test");

        // Act
        var result = repository.GetCompany(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesNameAndKeepsId()
    {
        // Arrange
        var (_, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Old name");
        var update = new Company("New name", company!.Id);

        // Act
        var result = repository.UpdateCompany(update);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New name", result.Name);
        Assert.Equal(company.Id, result.Id);
    }

    [Fact]
    public void AddCompanies_ReplacesCollectionAndReturnsCount()
    {
        // Arrange
        var context = new ApplicationContext();
        var repository = new Repository(context);
        context.Companies.Add(new Company("Old", 1));
        var companies = new List<Company>
        {
            new("First", 1),
            new("Second", 2)
        };

        // Act
        var count = repository.AddCompanies(companies);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, context.Companies.Count);
        Assert.DoesNotContain(context.Companies, c => c.Name == "Old");
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyAndDetachesEmployees()
    {
        // Arrange
        var (context, repository, _) = CreateEnvironment();
        var company = repository.AddCompany("Test")!;
        var employee1 = repository.AddEmployee("Ivan", company!);
        var employee2 = repository.AddEmployee("Petrov", company!);

        // Act
        repository.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(repository.GetEmployee(employee1!.Id, company.Id));
        Assert.Null(employee1.Company);
        Assert.Null(employee2!.Company);
        Assert.Empty(company.Employees);
    }
}
