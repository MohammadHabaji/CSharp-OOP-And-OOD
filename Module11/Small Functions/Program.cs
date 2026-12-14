var order = new Order("Mohammad A.", 3, 50.00m);

decimal total = CalculateTotal(order);
total = ApplyDiscount(order, total);

PrintReceipt(order, total);
SendConfirmation(order, total);


// ✅ 1. Only calculates total
static decimal CalculateTotal(Order order)
{
    return order.Quantity * order.UnitPrice;
}

// ✅ 2. Only applies discount
static decimal ApplyDiscount(Order order, decimal total)
{
    if (order.Quantity > 5)
        return total - (total * 0.10m);

    return total;
}

// ✅ 3. Only prints receipt
static void PrintReceipt(Order order, decimal total)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer : {order.CustomerName}");
    Console.WriteLine($"Quantity : {order.Quantity}");
    Console.WriteLine($"Price    : {order.UnitPrice:C2}");
    Console.WriteLine($"Total    : {total:C2}");
    Console.WriteLine("----------------------------------------");
}

// ✅ 4. Only sends confirmation
static void SendConfirmation(Order order, decimal total)
{
    Console.WriteLine($"Dear {order.CustomerName},");
    Console.WriteLine($"Your order of {order.Quantity} items");
    Console.WriteLine($"has been placed for {total:C2}.");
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
