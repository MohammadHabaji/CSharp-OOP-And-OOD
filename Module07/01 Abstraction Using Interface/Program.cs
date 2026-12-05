// IPayment payment = new PayPalPayment();
// payment.ProcessPayment();


// var orderService = new OrderService();

// orderService.Checkout(new CreditCardPayment());

// CryptoPayment payment = new CryptoPayment();
// // payment.ProcessPayment() // Compile error (explicit implimentation)

// IPayment payment2 = new CryptoPayment();
// payment2.ProcessPayment(); // Interface referent works with explicity implimentation

IPayment paymant1 =new CreditCardPayment();
OrderService order1=new OrderService(paymant1);
order1.Checkout();

class OrderService
{
    private IPayment paymentMethod{get;}
    public OrderService(IPayment pp)
    {
      paymentMethod=pp;
    }
    public void Checkout()
    {
        paymentMethod.ProcessPayment();
    }
}

interface IPayment
{
    void ProcessPayment();
}

class CreditCardPayment : IPayment
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing credit card payment");
    }
}

class PayPalPayment : IPayment
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing paypal payment");
    }
}

class CashPayment : IPayment
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing cash payment");
    }
}

class CryptoPayment : IPayment
{
    void IPayment.ProcessPayment()
    {
        Console.WriteLine("Processing cash payment");
    }
}