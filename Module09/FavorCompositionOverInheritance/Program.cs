using System;

while (true)
{
    Console.Clear();

    Console.WriteLine("""
                        Available Toppings
                        ------------
                        1. Tomato
                        2. Chicken
                        3. Cheese
                        4. Extra Cheese
                        5. Black Olives
                        6. Spinach
                        7. Green Peppers
                        8. Vegetarian
                        9. Mexican
                        0. Exit
                        """);

    if (!int.TryParse(Console.ReadLine(), out var choice) || choice == 0)
        break;

    Pizza pizza = new Pizza();

    switch (choice)
    {
      case 1:
            pizza.AddTopping(new Tomato());
            break;
        case 2:
            pizza.AddTopping(new Chicken());
            break;
        case 3:
            pizza.AddTopping(new Cheese());
            break;
        case 4:
            pizza.AddTopping(new ExtraCheese());
            break;
        case 5:
            pizza.AddTopping(new BlackOlives());
            break;
        case 6:
            pizza.AddTopping(new Spinach());
            break;
        case 7:
            pizza.AddTopping(new GreenPeppers());
            break;
        case 8:
            pizza.AddTopping(new Vegetarian());
            break;
        case 9:
            pizza.AddTopping(new Mexican());
            break;
        default:
            Console.WriteLine("Invalid choice. Press any key to continue...");
            Console.ReadKey();
            break;
    }

   
        Console.WriteLine(pizza);
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    
}

class Pizza
{
    public virtual string Title => "Pizza";
    public virtual decimal Price => 10m;

    public List<ITopping> Toppings { get; set; } = [];

    public void AddTopping(ITopping topping)
    {
        Toppings.Add(topping);
    }
    public override string ToString()
    {
        var total =Price;
        var lines = new List<string>()
        {
            "",
            Title,
            $"\tPrice: {Price:C}"
        };
        foreach (var topping in Toppings)
        {   
            total += topping.Price;
            lines.Add($"\t{topping.Title}: {topping.Price:C}");
        }
        lines.Add("\t--------------------");
        lines.Add($"\tTotal: {total:C}");
        return string.Join(Environment.NewLine, lines);
      
    }
}

class Chicken : ITopping
{
    public string Title => "Chicken";
    public decimal Price => 6.00m;
}

interface ITopping
{
    string Title { get; }
    decimal Price { get; }
}
class Tomato : ITopping
{
    public string Title => "Tomato";
    public decimal Price => 3.00m;
}

class Vegetarian : ITopping
{
    public string Title => "Vegetarian";
    public decimal Price => 4.00m;
}

class Mexican : ITopping    
{
    public string Title => "Mexican";
    public decimal Price => 7.00m;
}
class BlackOlives : ITopping
{
    public string Title => "Black Olives";
    public decimal Price => 2.00m;
}
class Spinach : ITopping
{
    public string Title => "Spinach";
    public decimal Price => 2.50m;
}
class Cheese : ITopping
{
    public string Title => "Cheese";
    public decimal Price => 1.50m;
}
class ExtraCheese : ITopping
{
    public string Title => "Extra Cheese";
    public decimal Price => 2.00m;
}
class GreenPeppers : ITopping
{
    public string Title => "Green Peppers";
    public decimal Price => 3.50m;
}