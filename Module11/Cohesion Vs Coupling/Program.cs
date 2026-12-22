var order = new Order("Mohammad H.", 3, 50.00m);

// ✅ Dependencies injected from outside — Low Coupling
var calculator = new OrderCalculator();
var printer = new ReceiptPrinter();
var emailSender = new EmailSender();

var manager = new OrderManager(calculator, printer, emailSender);
manager.ProcessOrder(order);

// ─── Model ───────────────────────────────────────────
class Order
{
    public string CustomerName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public Order(string customerName, int quantity, decimal unitPrice)
    {
        CustomerName = customerName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}

// ─── High Cohesion — only calculation lives here ─────
class OrderCalculator
{
    public decimal CalculateTotal(Order order)
    {
        return order.Quantity * order.UnitPrice;
    }

    public decimal ApplyDiscount(Order order, decimal total)
    {
        if (order.Quantity > 5)
            return total - (total * 0.10m);

        return total;
    }
}

// ─── High Cohesion — only printing lives here ────────
class ReceiptPrinter
{
    public void Print(Order order, decimal total)
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Customer : {order.CustomerName}");
        Console.WriteLine($"Quantity : {order.Quantity}");
        Console.WriteLine($"Price    : {order.UnitPrice:C2}");
        Console.WriteLine($"Total    : {total:C2}");
        Console.WriteLine("----------------------------------------");

    }
}

// ─── High Cohesion — only notification lives here ────
class EmailSender
{
    public void Send(string customerName, decimal total)
    {
        Console.WriteLine(
            $"Email: Dear {customerName}, " +
            $"your total is {total:C2}."
        );
    }
}

// ─── Low Coupling — depends on abstractions, not details ──
class OrderManager
{
    private readonly OrderCalculator _calculator;
    private readonly ReceiptPrinter _printer;
    private readonly EmailSender _emailSender;

    // ✅ Dependencies come FROM outside — not created inside
    public OrderManager(
        OrderCalculator calculator,
        ReceiptPrinter printer,
        EmailSender emailSender)
    {
        _calculator = calculator;
        _printer = printer;
        _emailSender = emailSender;
    }

    // ✅ Only orchestrates — does not do the work itself
    public void ProcessOrder(Order order)
    {
        decimal total = _calculator.CalculateTotal(order);
        total = _calculator.ApplyDiscount(order, total);

        _printer.Print(order, total);
        _emailSender.Send(order.CustomerName, total);
    }
}

