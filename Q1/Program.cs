using Task1;

class Operator
{
    public static void Main(string[] args)
    {
        Calculator cal = new Calculator();
        Console.WriteLine("Addition: " + cal.Addition(5, 6));
        Console.WriteLine("Subtraction: " + cal.Subtraction(9, 6));
        Console.WriteLine("Multiply: " + cal.Multiply(5, 6));
        Console.WriteLine("Division: " + cal.Division(8, 2));
        cal.OddEvenFinder(5);
    }
}
