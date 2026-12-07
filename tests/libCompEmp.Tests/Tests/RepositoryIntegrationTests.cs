using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompaniesAndEmployeesAreConsistent()
    {
        // Arrange
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        // Act
        var techCorp = repository.AddCompany("TechCorp");
        var softStudio = repository.AddCompany("SoftStudio");
        var ivan = repository.AddEmployee("Иван", techCorp!);
        var maria = repository.AddEmployee("Мария", techCorp!);
        var alex = repository.AddEmployee("Алекс", softStudio!);

        // Assert
        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(techCorp!, context.Companies);
        Assert.Contains(softStudio!, context.Companies);

        Assert.Equal(techCorp!.Id, ivan!.CompanyId);
        Assert.Equal(techCorp.Id, maria!.CompanyId);
        Assert.Equal(softStudio!.Id, alex!.CompanyId);
        Assert.Same(techCorp, ivan.Company);
        Assert.Same(techCorp, maria.Company);
        Assert.Same(softStudio, alex.Company);

        Assert.Same(techCorp, repository.GetCompany(techCorp.Id));
        Assert.Same(softStudio, repository.GetCompany(softStudio.Id));

        Assert.Same(ivan, repository.GetEmployee(ivan.Id, techCorp.Id));
        Assert.Same(maria, repository.GetEmployee(maria.Id, techCorp.Id));
        Assert.Same(alex, repository.GetEmployee(alex.Id, softStudio.Id));

        Assert.Equal(2, repository.GetEmployees(techCorp).Count());
        Assert.Single(repository.GetEmployees(softStudio));
    }

    [Fact]
    public void RemoveCompany_RemovesRelatedEmployeesAndBreaksLinks()
    {
        // Arrange
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("CascadeCompany")!;
        var employee1 = repository.AddEmployee("Employee 1", company)!;
        var employee2 = repository.AddEmployee("Employee 2", company)!;

        // Act
        repository.RemoveCompany(company);

        // Assert
        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(repository.GetEmployee(employee1.Id, company.Id));
        Assert.Null(employee1.Company);
        Assert.Null(employee2.Company);
        Assert.Empty(context.Companies);
        Assert.Empty(company.Employees);
    }
}
