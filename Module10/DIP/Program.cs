var employee = new Employee("Mohammad A.", 1000.00m);

var service = new SalaryService(new EmailNotification());


service.ProcessSalary(employee);

// ─── Low-level modules ───────────────────────────────
interface INotification
{
    void Send(string message);
}

class EmailNotification: INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}

class SmsNotification: INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}

// ─── High-level module ───────────────────────────────
class SalaryService
{
    public INotification Notification{get;}

    public SalaryService(INotification notification)
    {
        Notification = notification;
    }
    public void ProcessSalary(Employee emp)
    {
        Console.WriteLine($"Processing salary for {emp.Name}");

        var message = $"Dear {emp.Name},\n" +
                      $"Your net salary of ${emp.Salary}" +
                      " has been processed successfully.\n";

        Notification.Send(message);
    }
}


class Employee
{
    public string? Name { get; }
    public decimal Salary { get; }

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }
}