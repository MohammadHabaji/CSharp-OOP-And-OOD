// ─── 1. Entry Point ──────────────────────────────────

var order = new Order("Mohammad  A.", 3, 50.00m);
ProcessOrder(order);

// ─── 2. Main Flow ────────────────────────────────────

void ProcessOrder(Order order)
{
    decimal total = CalculateTotal(order);
    total = ApplyDiscount(order, total);

    PrintReceipt(order, total);
    SendConfirmation(order, total);
}

// ─── 3. Calculation ──────────────────────────────────

decimal CalculateTotal(Order order)
{
    return order.Quantity * order.UnitPrice;
}

decimal ApplyDiscount(Order order, decimal total)
{
    if (order.Quantity > 5)
        return total - (total * 0.10m);

    return total;
}

// ─── 4. Output ───────────────────────────────────────

void PrintReceipt(Order order, decimal total)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer : {order.CustomerName}");
    Console.WriteLine($"Quantity : {order.Quantity}");
    Console.WriteLine($"Price    : {order.UnitPrice:C2}");
    Console.WriteLine($"Total    : {total:C2}");
    Console.WriteLine("----------------------------------------");
}

void SendConfirmation(Order order, decimal total)
{
    var message = BuildConfirmationMessage(order, total);
    Console.WriteLine(message);
}

// ─── 5. Helpers ──────────────────────────────────────

string BuildConfirmationMessage(Order order, decimal total)
{
    return
        $"Dear {order.CustomerName},\n" +
        $"Your order of {order.Quantity} items\n" +
        $"has been placed for {total:C2}.";
}

// ─── 6. Model ────────────────────────────────────────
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

