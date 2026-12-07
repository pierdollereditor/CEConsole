using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Вывод перенаправлен — очистка консоли недоступна.
        }

        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($" {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        var companyName = employee.Company?.Name ?? "—";
        Console.WriteLine($"   [Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}]");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("───────────────────────────────────────");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
