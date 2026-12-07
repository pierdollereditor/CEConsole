using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.WriteLine();

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    CompaniesMenu();
                    break;
                case 2:
                    EmployeesMenu();
                    break;
                case 3:
                    ViewData();
                    break;
                case 4:
                    ClearAllData();
                    break;
                case 5:
                    return;
                default:
                    ViewUtils.PrintError("Введите корректное число.");
                    break;
            }
        }
    }

    private void CompaniesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;
                case 2:
                    ShowCompanies();
                    break;
                case 3:
                    UpdateCompany();
                    break;
                case 4:
                    RemoveCompany();
                    break;
                case 5:
                    return;
                default:
                    ViewUtils.PrintError("Введите корректное число.");
                    break;
            }
        }
    }

    private void EmployeesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;
                case 2:
                    ShowEmployees();
                    break;
                case 3:
                    UpdateEmployee();
                    break;
                case 4:
                    RemoveEmployee();
                    break;
                case 5:
                    return;
                default:
                    ViewUtils.PrintError("Введите корректное число.");
                    break;
            }
        }
    }

    private void AddCompany()
    {
        var name = ConsoleInput.ReadString("Название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            return;
        }

        var company = _repository.AddCompany(name);

        if (company is null)
        {
            ViewUtils.PrintError("Не удалось создать компанию.");
            return;
        }

        ViewUtils.PrintMessage($"Компания создана: [ID: {company.Id}] {company.Name}");
    }

    private void ShowCompanies()
    {
        var companies = _repository.GetCompanies().ToList();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Список компаний пуст.");
            return;
        }

        foreach (var company in companies)
            ViewUtils.PrintCompanyInfo(company);
    }

    private void UpdateCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var name = ConsoleInput.ReadString("Новое название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            return;
        }

        var updated = _repository.UpdateCompany(new Company(name, company.Id));

        if (updated is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        ViewUtils.PrintMessage($"Компания обновлена: [ID: {updated.Id}] {updated.Name}");
    }

    private void RemoveCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        if (!ConsoleInput.Confirm("Удалить компанию и всех её сотрудников?"))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            return;
        }

        _repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания удалена.");
    }

    private void AddEmployee()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var name = ConsoleInput.ReadString("Имя сотрудника: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            return;
        }

        var employee = _repository.AddEmployee(name, company);

        if (employee is null)
        {
            ViewUtils.PrintError("Не удалось создать сотрудника.");
            return;
        }

        ViewUtils.PrintMessage($"Сотрудник создан: [Emp.ID: {employee.Id}] {employee.Name}");
    }

    private void ShowEmployees()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var employees = _repository.GetEmployees(company).ToList();

        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("У компании нет сотрудников.");
            return;
        }

        foreach (var employee in employees)
            ViewUtils.PrintEmployeeInfo(employee);
    }

    private void UpdateEmployee()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var employeeId = ConsoleInput.ReadInt("ID сотрудника: ");
        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        var name = ConsoleInput.ReadString("Новое имя сотрудника: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            return;
        }

        var updated = _repository.UpdateEmployee(new Employee(name, employee.Id, company), company);

        if (updated is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        ViewUtils.PrintMessage($"Сотрудник обновлён: [Emp.ID: {updated.Id}] {updated.Name}");
    }

    private void RemoveEmployee()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var employeeId = ConsoleInput.ReadInt("ID сотрудника: ");
        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        if (!ConsoleInput.Confirm("Удалить сотрудника?"))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            return;
        }

        _repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");

        var companies = _repository.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");

        foreach (var company in companies)
        {
            Console.WriteLine();
            ViewUtils.PrintCompanyInfo(company);

            foreach (var employee in company.Employees)
                ViewUtils.PrintEmployeeInfo(employee);
        }
    }

    private void ClearAllData()
    {
        if (!ConsoleInput.Confirm("Очистить все данные?"))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            return;
        }

        _repository.Context.Companies.Clear();
        ViewUtils.PrintMessage("Все данные очищены.");
    }
}
