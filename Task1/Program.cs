using System;

class Program
{
    static void Main(string[] args)
    {
        Rectangle rect = new Rectangle();

        Console.Write("Enter length: ");
        rect.Length = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter breadth: ");
        rect.Breadth = double.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"Area: {rect.GetArea()}");
        Console.WriteLine($"Perimeter: {rect.GetPerimeter()}");
        Console.WriteLine(rect.ShowDetails());
    }
}
