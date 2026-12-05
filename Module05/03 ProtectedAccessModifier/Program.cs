var veggie = new VeggiePizza("Large");
// veggie.Size = "Large"; // ❌ Compile-Error Not accessible from outside 

class Pizza
{
    //  Accessible inside the class  where it is defined (base class)
    protected string? Size { get; set; }

    public void RollDough()
    {
        Console.WriteLine("Rolling Dough ...");
    }

    public void SpreadSauce()
    {
        Console.WriteLine("Spreading Sauce ...");
    }

    public void AddBaseCheese()
    {
        Console.WriteLine("Add Base Mozarella...");
    }
}

class CheesePizza: Pizza
{
    public CheesePizza(string size)
    {
        // Accessible in derived classes of the base class 
        Size = size;
    }

    public void AddExtraCheese()
    {
        Console.WriteLine("Add Extra Cheese");
    }
}

class VeggiePizza: Pizza
{
    public VeggiePizza(string size)
    {
        // Accessible in derived classes of the base class 
        Size = size;
    }

    public void AddVegetables()
    {
        Console.WriteLine("Add Green peper , black olives, onion..");
    }
}

class MexicanPizza: Pizza
{
    public MexicanPizza(string size)
    {
        // Accessible in derived classes of the base class 
        Size = size;
    }

    public void AddSpicyMeat()
    {
        Console.WriteLine("Add spicy meat...");
    }
}