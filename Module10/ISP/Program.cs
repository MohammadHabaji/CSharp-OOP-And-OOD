List<Employee> employees = [
    new Staff
    {
        EmployeeNo = "2017-FI-1343",
        Name = "Cochran Cole",
        Salary = 1000
    },
    new Consultant
    {
        EmployeeNo = "2018-FI-1755",
        Name = "Jaclyn Wolfe",
        Salary = 1000,
    },
    new Daylabourer
    {
        EmployeeNo = "2016-IT-1441",
        Name = "Cochran Cole",
        Salary = 1000,
    }
];

foreach (var emp in employees)
{
    Console.WriteLine(emp.PrintSlip());
}

abstract class Employee
{
    public string? EmployeeNo { get; set; }
    public string? Name { get; set; }
    public decimal Salary { get; set; }

    protected abstract decimal CalculateNetSalary();
    public virtual string PrintSlip()
    {
        return
        "" +
        "----------------------------------------\n" +
        $"SALARY RECEIPT ({GetType()})           \n" +
        "----------------------------------------\n" +
        $"• No: {EmployeeNo}\n" +
        $"• Name: {Name}\n";
    }
}

interface IEntitlement
{
    
}
interface IPension: IEntitlement
{
    decimal CalculatePension();
}
interface IHealthInsurance:IEntitlement
{
    
    decimal CalculateHealthInsurance();
}
interface ITransportation:IEntitlement
{
    decimal CalculateTransportationReimbursement();
}
interface IBonuses:IEntitlement
{
    decimal CalculateBonuses();
}
interface IRentalSubsidy:IEntitlement
{
    decimal CalculateRentalSubsidy();
}


class Consultant : Employee, IBonuses, IHealthInsurance, ITransportation{
    public decimal CalculateBonuses() => Salary * 0.05m;
    public decimal CalculateHealthInsurance() => 300m;

    public decimal CalculateTransportationReimbursement() => 150m;

    protected override decimal CalculateNetSalary()
    {
        return Salary
             + CalculateBonuses()
             + CalculateHealthInsurance()
             + CalculateTransportationReimbursement();
    }

    public override string PrintSlip()
    {
        return
            base.PrintSlip() +
            $"• Basic Salary: ${Salary}\n" +
            $"  + Bonuses: ${CalculateBonuses()}\n" +
            $"  + Health Insurance: ${CalculateHealthInsurance()}\n" +
            $"  + Transport: ${CalculateTransportationReimbursement()}\n" +
            "----------------------------------------\n" +
            $"Net Salary: ${CalculateNetSalary()}\n";
    }
}

class Daylabourer : Employee, IHealthInsurance, ITransportation
{    public decimal CalculateHealthInsurance() => 300m;

    public decimal CalculateTransportationReimbursement() => 150m;

    protected override decimal CalculateNetSalary()
    {
        return Salary
             + CalculateHealthInsurance()
             + CalculateTransportationReimbursement();
    }

    public override string PrintSlip()
    {
        return
            base.PrintSlip() +
            $"• Basic Salary: ${Salary}\n" +
            $"  + Health Insurance: ${CalculateHealthInsurance()}\n" +
            $"  + Transport: ${CalculateTransportationReimbursement()}\n" +
            "----------------------------------------\n" +
            $"Net Salary: ${CalculateNetSalary()}\n";
    }
}

class Staff : Employee, IBonuses, IHealthInsurance, IPension, IRentalSubsidy
{
    public decimal CalculateBonuses() => Salary * 0.05m;
    public decimal CalculateHealthInsurance() => 300m;
    public decimal CalculatePension() => Salary * 0.025m;
    public decimal CalculateRentalSubsidy() => 150m;

    protected override decimal CalculateNetSalary()
    {
        return Salary
             + CalculateBonuses()
             + CalculateHealthInsurance()
             + CalculateRentalSubsidy()
             - CalculatePension();
    }

    public override string PrintSlip()
    {
        return
            base.PrintSlip() +
            $"• Basic Salary: ${Salary}\n" +
            $"  + Bonuses: ${CalculateBonuses()}\n" +
            $"  + Health Insurance: ${CalculateHealthInsurance()}\n" +
            $"  + Rental Subsidy: ${CalculateRentalSubsidy()}\n" +
            $"  + Pension (-): ${CalculatePension()}\n" +
            "----------------------------------------\n" +
            $"Net Salary: ${CalculateNetSalary()}\n";
    }
}