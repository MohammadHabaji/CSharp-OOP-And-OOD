var veggiePizza1 =new VeggiePizza(size:"Large",hasOlives:true,hasMushrooms: true,hasOnions:false );
veggiePizza1.ShowInfo();
class Pizza
{

    protected string? Size { get; set; }
    public Pizza(string size)
    {
        Size = size;
    }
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

    public void ShowInfo()
    {
        System.Console.WriteLine($"Size: {Size}");
    }
}

class CheesePizza: Pizza
{
    public CheesePizza(string size)
    :base( size)
    {
     
    }

    public void AddExtraCheese()
    {
        Console.WriteLine("Add Extra Cheese");
    }
    public void ShowInfo()
    {
        System.Console.WriteLine("Cheese Pizza");
        base.ShowInfo();
    }

}

class VeggiePizza: Pizza
{
    private bool HasOlives{get;}
    private bool HasMushrooms{get;}
    private bool HasOnions {get;}
    public VeggiePizza(string size, bool hasOlives, bool hasMushrooms,bool hasOnions  )
    : base(size)
    {
        this.HasOlives= hasOlives;
        this.HasMushrooms= hasMushrooms;
        this.HasOnions= hasOnions;
    }

    public void AddVegetables()
    {
        Console.WriteLine("Add Green peper , black olives, onion..");
    }
    public void ShowInfo()
    {
        System.Console.WriteLine("Veggie Pizza");
        System.Console.WriteLine($"Has Olives: {(HasOlives ? "Yes" : "No")}");
        System.Console.WriteLine($"Has Mushrooms: {(HasMushrooms ? "Yes" : "No") }");
        System.Console.WriteLine($"Has Onions: {(HasOnions? "Yes" : "No")}");
        base.ShowInfo();
    }

}

class MexicanPizza: Pizza
{
    private string SpiceLevel {get;}
    public MexicanPizza(string size, string spiceLevel)
    :base(size)
    {
        this.SpiceLevel= spiceLevel;
    }

    public void AddSpicyMeat()
    {
        Console.WriteLine("Add spicy meat...");
    }
    public void ShowInfo()
    {
        System.Console.WriteLine("Mexican Pizza");
        System.Console.WriteLine($"Spice Level: {SpiceLevel} " );
        base.ShowInfo();
    }

}