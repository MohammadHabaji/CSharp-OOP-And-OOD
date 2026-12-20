try
{
    var order = new Order("Mohammad A.", 0, -50.00m);

    decimal total = CalculateTotal(order);

    total = ApplyDiscount(order, total);

    PrintReceipt(order, total);
}
catch (ArgumentException ex)
{
    // ✅ Caught — clear message, program doesn't crash
    Console.WriteLine($"Order Error: {ex.Message}");
}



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
void PrintReceipt(Order order, decimal total)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer : {order.CustomerName}");
    Console.WriteLine($"Quantity : {order.Quantity}");
    Console.WriteLine($"Price    : {order.UnitPrice:C2}");
    Console.WriteLine($"Total    : {total:C2}");
    Console.WriteLine("----------------------------------------");
}

class Order
{
    public string CustomerName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public Order(string customerName, int quantity, decimal unitPrice)
    {
        // ✅ Validate at the gate — bad data never gets in
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException($"Quantity must be greater than zero. Got: {quantity}");

        if (unitPrice <= 0)
            throw new ArgumentException($"Unit price must be greater than zero. Got: {unitPrice}");

        CustomerName = customerName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
