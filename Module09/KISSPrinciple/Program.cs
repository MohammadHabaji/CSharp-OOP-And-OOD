var discountCalculator =new DiscountCalculator();

var finalPrice= discountCalculator.Calculate("vip", 100);

Console.WriteLine($"Final price for VIP customer: {finalPrice}");
public class DiscountCalculator
{

    public double Calculate(string customerType, double price)
    {
        if(customerType == "vip")
        {
            price *= 0.8; // 20% discount for VIP customers
        }
        else if(customerType == "standard")
        {
            price *= 0.9; // 10% discount for standard customers
        }
        return price;
    }
}