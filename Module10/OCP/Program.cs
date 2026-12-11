
List<Question> questions = [
    new WHQuestion
    {
        Title = "What are the four pillars of OOP?",
        Mark = 8
    },
    new MultipleChoiceQuestion
    {
        Title = "Which of the following are value types?",
        Mark = 6,
        Choices = new List<string>
        {
            "A: Integer",
            "B: Array",
            "C: Single",
            "D: String",
            "E: Long",
        }
    },
    new TrueFalseQuestion
    {
        Title = "Earth is Bigger than sun?",
        Mark = 4
    }
];

foreach (var question in questions)
{
    question.Print();
}

abstract class Question
{
    public string? Title { get; set; }

    public int Mark { get; set; }



    public  virtual void Print()
    {
        Console.WriteLine($"{Title} [{Mark}]");
    
    }
}



class WHQuestion: Question
{
    public override void Print()
    {
        base.Print();
        Console.WriteLine("  _____________________________");
        Console.WriteLine("  _____________________________");
        Console.WriteLine("  _____________________________");
        
    }
}
class TrueFalseQuestion: Question
{
    public override void Print()
    {
        base.Print();
        Console.WriteLine("  1. T");
        Console.WriteLine("  2. F");
    }
}
class MultipleChoiceQuestion : Question
{
    public List<string> Choices { get; set; } = new List<string>();
    public override void Print()
    {
        
        base.Print();
        foreach (var choice in Choices){      
              Console.WriteLine($"  {choice}");
    }
    }
}