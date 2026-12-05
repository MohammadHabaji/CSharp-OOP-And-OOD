// =======================
// USAGE — Manager
// =======================
var manager = new Manager(
    id: 1,
    name: "Mohammad",
    hourRate: 50m,
    totalHours: 160,
    hireDate: new DateTime(2020, 1, 1),
    teamSize: 8,
  manageBonus : 100m
);

manager.PrintSalarySlip();


// =======================
// USAGE — SalesEmployee
// =======================
var sales = new SalesAgent(
    id: 2,
    name: "Sara",
    hourRate: 40m,
    totalHours: 160,
    hireDate: new DateTime(2021, 5, 10),
    commissionRate: 0.10m,
    totalSales: 20000m,
    targetAchieved: true

);

sales.PrintSalarySlip();


// =======================
// USAGE — Developer
// =======================
var developer = new Developer(
    id: 3,
    name: "Omar",
    hourRate: 60m,
    totalHours: 160,
    hireDate: new DateTime(2019, 3, 15),
    overtimeHours: 20,
    overtimeRate: 90m
);

developer.PrintSalarySlip();


// =======================
// USAGE — Intern
// =======================
var intern = new Intern(
    id: 4,
    name: "Lina",
    hourRate: 20m,
    totalHours: 160,
    hireDate: new DateTime(2023, 6, 1),
    universityName: "Concordia",
    isPaidIntern: true,
    supervisorEmail: "supervisor@company.com"
);

intern.PrintSalarySlip();
class Employee
{
    public int Id{get;}
    public string? Name{get;}
    public decimal HourRate{get;}
    public decimal TotalHours{get;}
    public DateTime HireDate{get;}
    protected decimal BaseSalary
    {
        get
        {
            return TotalHours * HourRate;
        }
    }
    protected Employee(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate)
    {
        Id = id;
        Name = name;
        HourRate = hourRate;
        TotalHours = totalHours;
        HireDate = hireDate;
    }
    protected void PrintBasicInfo()
    {
        Console.WriteLine($"Id         : {Id}");
        Console.WriteLine($"Name       : {Name}");
        Console.WriteLine($"Hire Date  : {HireDate:yyyy-MM-dd}");
        Console.WriteLine($"Base Salary: ${BaseSalary}");
    }

}

class Manager : Employee
{
    public byte TeamSize { get;}
    public decimal ManageBonus{get;}
    public Manager(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, byte teamSize, decimal manageBonus) 
    : base(id, name, hourRate, totalHours, hireDate)
    {
        TeamSize = teamSize;
        ManageBonus = manageBonus;
    }

    public decimal CalculateSalary()
    {
       decimal bonus =TeamSize * ManageBonus;

      decimal NetSalary = base.BaseSalary* bonus;
      return NetSalary;
    }
        public void PrintSalarySlip()
    {
        Console.WriteLine("===== Manager =====");

        base.PrintBasicInfo();

        Console.WriteLine($"Team Size  : {TeamSize}");
        Console.WriteLine($"Bonus      : ${TeamSize * ManageBonus}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }


}

class SalesAgent : Employee
{

    public decimal CommissionRate{get;}
    public decimal TotalSales{get;}
    public bool TargetAchieved{get;}
    public SalesAgent(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, decimal commissionRate, decimal totalSales, bool targetAchieved) 
    : base(id, name, hourRate, totalHours, hireDate)
    {
        CommissionRate = commissionRate;
        TotalSales = totalSales;
        TargetAchieved = targetAchieved;
    }

    

    public decimal CalculateSalary()
    {
        var commission =TargetAchieved ?TotalSales* CommissionRate : 0;
        return base.BaseSalary *commission;
    }
      public void PrintSalarySlip()
    {
        Console.WriteLine("===== Sales Employee =====");

        base.PrintBasicInfo();

        Console.WriteLine($"Total Sales: ${TotalSales}");
        Console.WriteLine($"Commission : ${TotalSales * CommissionRate}");
        Console.WriteLine($"{(TargetAchieved ? "Target Hit" : "Target NOT Hit")}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }

}

class Developer : Employee
{

    public int OvertimeHours{get;}
    public decimal OvertimeRate{get;}

    public Developer(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, int overtimeHours, decimal overtimeRate)
     : base(id, name, hourRate, totalHours, hireDate)
    {
        OvertimeHours = overtimeHours;
        OvertimeRate = overtimeRate;
    }

    public decimal CalculateSalary()
    {
        var overtime =OvertimeHours * OvertimeRate;
        return base.BaseSalary * overtime;
    }
        public void PrintSalarySlip()
    {
        Console.WriteLine("===== Developer =====");

        base.PrintBasicInfo();

        Console.WriteLine($"Overtime   : ${OvertimeHours * OvertimeRate}");
        Console.WriteLine($"Net Salary : ${CalculateSalary()}");
        Console.WriteLine();
    }
}

class Intern : Employee
{

    public string? UniversityName{get;}
    public bool IsPaidIntern{get;}
    public string? SupervisorEmail{get;}

    public Intern(int id, string? name, decimal hourRate, decimal totalHours, DateTime hireDate, string? universityName, bool isPaidIntern, string? supervisorEmail)
    : base(id, name, hourRate, totalHours, hireDate)
    {
        UniversityName = universityName;
        IsPaidIntern = isPaidIntern;
        SupervisorEmail = supervisorEmail;
    }
    public decimal CalculateSalary()
    {
        return IsPaidIntern ? base.BaseSalary : 0;
    }
    public void PrintSalarySlip()
    {
        Console.WriteLine("===== Intern =====");

        base.PrintBasicInfo();

        Console.WriteLine($"University : {UniversityName}");
        Console.WriteLine($"Paid       : {IsPaidIntern}");
        Console.WriteLine($"Supervisor : {SupervisorEmail}");

        Console.WriteLine($"Net Salary : ${CalculateSalary()}"); 
        Console.WriteLine();
    }
}