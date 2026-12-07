var order = new Order("Mohammad", "123 main st.");

order.Cart.AddItemToCart(new Product("soda", 1.99m, 3));
order.Cart.AddItemToCart(new Product("ice-cream", 2.99m, 2));

order.Cart.ShowCartDetail();

var paymentService = new PaymentService();
paymentService.Pay(11.95m, order);

var shippingService = new ShippingService();
shippingService.Ship(order);

class ShoppingCart
{
    private List<Product> _items { get; }=[];
    public void AddItemToCart(Product item)
    {
       _items.Add(item);
    }
    public void RemoveItemFromCart(Product item)
    {
        _items.Remove(item);
    }
    public decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in _items)
        {
            total += item.Price * item.Quantity;
        }
        return total;
    }

    public void ShowCartDetail()
    {
        foreach (var item in _items)
        {
            Console.WriteLine($"Product: {item.Name} ........... ${item.Price} x {item.Quantity} ");
        }
        Console.WriteLine("-------------------");
        Console.WriteLine($"Total: ${CalculateTotal()}");
    }

}

class ShippingService
{
    public void Ship(Order order)
    {
        Console.WriteLine($"Thanks you '{order.Customer}', your order on its way to '{order.Address}'");
    }
}
class PaymentService
{
    public void Pay(decimal amount, Order order)
    {  
        var total = order.Cart.CalculateTotal();

        if (amount != total)
            throw new InvalidOperationException("Amount mismatch.");

        Console.WriteLine("Payment done!");
    }
}
class Order
{
    public string? Customer { get; }
    public string? Address { get; }

    public ShoppingCart Cart { get; } = new ();
    public Order(string? customer, string? address)
    {
        Customer = customer;
        Address = address;
    }
   


}
public class Product
{
    public string? Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    public Product(string? name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}