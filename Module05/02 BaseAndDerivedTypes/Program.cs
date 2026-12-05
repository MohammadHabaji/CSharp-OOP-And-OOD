
var veggiePizza = new VeggiePizza();

var type = typeof(VeggiePizza);

while(type != null)
{
    Console.Write(type.Name);
    if(type.BaseType != null)
    {
        Console.Write("->");
    }

    type = type.BaseType;
}

class Pizza
{
    public string? Size { get; set; }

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
    public void AddExtraCheese()
    {
        Console.WriteLine("Add Extra Cheese");
    }
}

class VeggiePizza: Pizza
{
    public void AddVegetables()
    {
        Console.WriteLine("Add Green peper , black olives, onion..");
    }
}

class MexicanPizza: Pizza
{
    public void AddSpicyMeat()
    {
        Console.WriteLine("Add spicy meat...");
    }
}