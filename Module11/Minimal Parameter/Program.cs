// ✅ Clean — one object tells the whole story
var order = new Order(
    customerName: "Mohammad A.",
    quantity: 3,
    unitPrice: 50.00m,
    currency: "USD",
    couponCode: "DISCOUNT10",
    applyDiscount: true
);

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

// ─── Apply Discount ─────────────────────────────────────
decimal ApplyDiscount(Order order, decimal total)
{
    if (order.ApplyDiscount)
        return total - (total * 0.10m);

    return total;
}

// ─── Output ──────────────────────────────────────────
void PrintReceipt(Order order, decimal total)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Customer : {order.CustomerName}");
    Console.WriteLine($"Quantity : {order.Quantity}");
    Console.WriteLine($"Price    : {order.UnitPrice:C2} {order.Currency}");
    Console.WriteLine($"Coupon   : {order.CouponCode}");
    Console.WriteLine($"Total    : {total:C2} {order.Currency}");
    Console.WriteLine("----------------------------------------");
}

// ─── Model ───────────────────────────────────────────
class Order
{
    public string CustomerName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public string Currency { get; }
    public string CouponCode { get; }
    public bool ApplyDiscount { get; }

    public Order(
        string customerName,
        int quantity,
        decimal unitPrice,
        string currency,
        string couponCode,
        bool applyDiscount)
    {
        CustomerName = customerName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Currency = currency;
        CouponCode = couponCode;
        ApplyDiscount = applyDiscount;
    }
}