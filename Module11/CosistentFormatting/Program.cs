var order = new Order("Mohammad H.", 3, 50.00m);

ProcessOrder(order);

// ─── Main Flow ───────────────────────────────────────
void ProcessOrder(Order order)
{
    decimal total = CalculateTotal(order);
    total = ApplyDiscount(order, total);

    PrintReceipt(order, total);
}

// ─── Calculation ─────────────────────────────────────
decimal CalculateTotal(Order order)
{
    return order.Quantity * order.UnitPrice;
}

decimal ApplyDiscount(Order order, decimal total)
{
    bool qualifiesForDiscount = order.Quantity > 5;

    if (qualifiesForDiscount)
        return total - (total * 0.10m);

    return total;
}

// ─── Output ──────────────────────────────────────────
void PrintReceipt(Order order, decimal total)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer : {order.CustomerName}");
    Console.WriteLine($"Quantity : {order.Quantity}");
    Console.WriteLine($"Price    : {order.UnitPrice:C2}");
    Console.WriteLine($"Total    : {total:C2}");
    Console.WriteLine("----------------------------------------");
}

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
