
var address = new Address("Cairo");

var customwe = new Customer("Mohammad", address);

var order = new Order(customwe);

OrderService.ProcessOrder(order);

class OrderService
{
    public static void ProcessOrder(Order order)
    {
        string city = order.GetCustomerCity();

        if (city == "Cairo")
        {
            Console.WriteLine("Apply local discounts");
        }
        else
        {
            Console.WriteLine("Apply International discounts");
        }
    }
}

class Order
{
    public Customer Customer { get; }

    public Order(Customer customer)
    {
        Customer = customer;
    }

    public string GetCustomerCity()
    {
        return Customer.GetCity();
    }
}
class Customer
{
    public string Name { get; }
    public Address Address { get; }

    public Customer(string name, Address address)
    {
        Name = name;
        Address = address;
    }

    internal string GetCity()
    {
        return Address.City;
    }
}

class Address
{
    public string City { get; }

    public Address(string city)
    {
        City = city;
    }
}