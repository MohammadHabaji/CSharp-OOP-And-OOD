Employee[] employees = [
    new Developer(
    id: 3,
    name: "Omar",
    hourRate: 60m,
    totalHours: 160,
    hireDate: new DateTime(2019, 3, 15),
    overtimeHours: 20,
    overtimeRate: 90m
),
    new Intern(
    id: 4,
    name: "Lina",
    hourRate: 20m,
    totalHours: 160,
    hireDate: new DateTime(2023, 6, 1),
    universityName: "Concordia",
    isPaidIntern: true,
    supervisorEmail: "supervisor@company.com"
),
    new SalesAgent(
    id: 2,
    name: "Sara",
    hourRate: 40m,
    totalHours: 160,
    hireDate: new DateTime(2021, 5, 10),
    commissionRate: 0.10m,
    totalSales: 20000m,
    targetAchieved: true
),
    new Manager(
    id: 1,
    name: "Ahmad",
    hourRate: 50m,
    totalHours: 160,
    hireDate: new DateTime(2020, 1, 1),
    teamSize: 8,
    managerBonus: 100m
)
];

foreach(var employee in employees)
{
   Console.WriteLine(employee);
}
class Employee: Object
{
    public int Id {get;}
    public string? Name {get;}
    public decimal HourRate {get;}
    public decimal TotalHours {get;}
    public DateTime HireDate {get;}

    protected Employee(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate)
    {
        Id = id;
        Name = name;
        HourRate = hourRate;
        TotalHours = totalHours;
        HireDate = hireDate;
    }

    public virtual decimal CalculateSalary()
    {
        return TotalHours * HourRate;    
    }

    public virtual void PrintSalarySlip()
    {
        Console.WriteLine($"Id         : {Id}");
        Console.WriteLine($"Name       : {Name}");
        Console.WriteLine($"Hire Date  : {HireDate:yyyy-MM-dd}");
        Console.WriteLine($"Base Salary: ${TotalHours * HourRate}");
    }

    public override string ToString()
    {
        return $"[{this.GetType().Name}] -> Id: {Id}, Name: {Name}, Hiredate: {HireDate:yyyy-MM-dd}";
    }
}

class Manager : Employee
{
    
    public int TeamSize {get;}
    public decimal ManagerBonus {get;}

    public Manager(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, int teamSize, decimal managerBonus)
        :base (id, name, hourRate, totalHours, hireDate)
    {
        TeamSize = teamSize;
        ManagerBonus = managerBonus;
    }

    public sealed override decimal CalculateSalary()
    {
        var bonus = TeamSize * ManagerBonus;
        return base.CalculateSalary() + bonus;
    }

    public override void PrintSalarySlip()
    {
        Console.WriteLine("===== Manager =====");

        base.PrintSalarySlip();

        Console.WriteLine($"Team Size  : {TeamSize}");
        Console.WriteLine($"Bonus      : ${TeamSize * ManagerBonus}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }

    public override string ToString()
    {
        return base.ToString() + $", TeamSize: {TeamSize}, Bonus: {ManagerBonus}";
    }
}

class SalesAgent : Employee
{
    
    public decimal CommissionRate {get;}
    public decimal TotalSales {get;}
    public bool TargetAchieved {get;}
    public SalesAgent(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, decimal commissionRate, decimal totalSales, bool targetAchieved)
        :base (id, name, hourRate, totalHours, hireDate)
    {
        CommissionRate = commissionRate;
        TotalSales = totalSales;
        TargetAchieved = targetAchieved;
    }

    public override decimal CalculateSalary()
    {
        var commission = TargetAchieved ? TotalSales * CommissionRate : 0m;
        return base.CalculateSalary() + commission;
    }

    public override void PrintSalarySlip()
    {
        Console.WriteLine("===== Sales Employee =====");

        base.PrintSalarySlip();

        Console.WriteLine($"Total Sales: ${TotalSales}");
        Console.WriteLine($"Commission : ${TotalSales * CommissionRate}");
        Console.WriteLine($"{(TargetAchieved ? "Target Hit" : "Target NOT Hit")}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }

    public override string ToString()
    {
        return base.ToString() + $", TotalSales: {TotalSales}, CommissionRate: {CommissionRate}, TargetAchieved: {TargetAchieved}";
    }
}

class Developer : Employee
{
    
    public int OvertimeHours {get;}
    public decimal OvertimeRate {get;}

    public Developer(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, int overtimeHours, decimal overtimeRate)
        :base (id, name, hourRate, totalHours, hireDate)
    {
        OvertimeHours = overtimeHours;
        OvertimeRate = overtimeRate;
    }

    public override decimal CalculateSalary()
    {
        var overtimePay =  OvertimeHours * OvertimeRate;
        return base.CalculateSalary() + overtimePay;
    }

    public override void PrintSalarySlip()
    {
        Console.WriteLine("===== Developer =====");

        base.PrintSalarySlip();

        Console.WriteLine($"Overtime   : ${OvertimeHours * OvertimeRate}");
        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }

    public override string ToString()
    {
        return base.ToString() + $", OvertimeHours: {OvertimeHours}, OvertimeRate: {OvertimeRate}";
    }
}

class Intern : Employee
{
    
    public string? UniversityName {get;}
    public bool IsPaidIntern {get;}
    public string? SupervisorEmail {get;}


    public Intern(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, string? universityName, bool isPaidIntern, string? supervisorEmail)
        :base (id, name, hourRate, totalHours, hireDate)
    {
        UniversityName = universityName;
        IsPaidIntern = isPaidIntern;
        SupervisorEmail = supervisorEmail;
    }

    public override decimal CalculateSalary()
    {
        
        return IsPaidIntern ? base.CalculateSalary() : 0m;
    }

    public override void PrintSalarySlip()
    {
        Console.WriteLine("===== Intern =====");

        base.PrintSalarySlip();

        Console.WriteLine($"University : {UniversityName}");
        Console.WriteLine($"Paid       : {IsPaidIntern}");
        Console.WriteLine($"Supervisor : {SupervisorEmail}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}"); 
        Console.WriteLine();
    }

    public override string ToString()
    {
        return base.ToString() + $"  UniversityName: {UniversityName}, IsPaidIntern: {IsPaidIntern}, SupervisorEmail: {SupervisorEmail}";
    }
}