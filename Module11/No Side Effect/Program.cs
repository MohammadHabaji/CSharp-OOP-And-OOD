var order = new Order("Mohammad A.", 3, 50.00m);

// ✅ Each function does exactly what its name says
decimal total = CalculateTotal(order);
bool discountApplied = HasDiscount(order);
total = ApplyDiscount(order, total);
DateTime processedAt = DateTime.Now;

PrintReceipt(order, total, discountApplied, processedAt);


// ✅ Only calculates — touches nothing else
decimal CalculateTotal(Order order)
{
    return order.Quantity * order.UnitPrice;
}

// ✅ Only checks — changes nothing
bool HasDiscount(Order order)
{
    return order.Quantity > 5;
}

// ✅ Only applies discount — changes nothing on order
decimal ApplyDiscount(Order order, decimal total)
{
    if (HasDiscount(order))
        return total - (total * 0.10m);

    return total;
}

// ✅ Only prints — calculates nothing, changes nothing
void PrintReceipt(Order order, decimal total, bool discountApplied, DateTime processedAt)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer  : {order.CustomerName}");
    Console.WriteLine($"Quantity  : {order.Quantity}");
    Console.WriteLine($"Price     : {order.UnitPrice:C2}");
    Console.WriteLine($"Discount  : {(discountApplied ? "Yes" : "No")}");
    Console.WriteLine($"Total     : {total:C2}");
    Console.WriteLine($"Processed : {processedAt:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine("----------------------------------------");
}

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
