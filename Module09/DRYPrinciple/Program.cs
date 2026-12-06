var order = new Order(1, 100m);

OrderService.PrintReceipt(order);
OrderService.SendInvoice(order);

class OrderService
{
    private static decimal CalculateFinalAmount(Order order)
    {
        decimal tax = order.Total * 0.15m;
        decimal finalAmount = order.Total + tax;
        return finalAmount;
    }

    public static void PrintReceipt(Order order)
    {
        decimal finalAmount = CalculateFinalAmount(order);
        Console.WriteLine($"Total: {finalAmount:C}");
    }

    public static void SendInvoice(Order order)
    {
        decimal finalAmount = CalculateFinalAmount(order);
        Console.WriteLine($"Invoice amount: {finalAmount}");
    }
}
class Order
{
    public int Id {get;}
    public decimal Total {get;}

    public Order(int id, decimal total)
    {
        Id = id;
        Total = total;
        
    }
}