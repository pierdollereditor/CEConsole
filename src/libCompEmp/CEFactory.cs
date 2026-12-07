namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();

        var companies = _repo.Context.Companies;
        var id = companies.Count == 0 ? 1 : companies.Max(c => c.Id) + 1;
        var company = new Company(companyName, id);

        companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        var company = _repo.GetCompany(companyId);
        if (company is null)
            return null;

        return CreateEmployeeInternal(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return null;

        var existingCompany = _repo.GetCompany(company.Id);
        if (existingCompany is null)
            return null;

        return CreateEmployeeInternal(employeeName, existingCompany);
    }

    private static Employee CreateEmployeeInternal(string employeeName, Company company)
    {
        var id = company.Employees.Count == 0 ? 1 : company.Employees.Max(e => e.Id) + 1;
        var employee = new Employee(employeeName, id, company);

        company.Employees.Add(employee);
        return employee;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }
}
