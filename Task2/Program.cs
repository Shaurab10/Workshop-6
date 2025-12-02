using System;

class Program
{
    static void Main(string[] args)
    {
       
        Calculate calc;                    

        calc = Calculator.Add;
        Console.WriteLine("Add: " + calc(10, 5));       

        calc = Calculator.Subtract;
        Console.WriteLine("Subtract: " + calc(10, 5));   

        double price = 1000.0;

        DiscountStrategy strategy;

        strategy = DiscountCalculator.FestivalDiscount;
        Console.WriteLine("Festival price: " + strategy(price));

        strategy = DiscountCalculator.SeasonalDiscount;
        Console.WriteLine("Seasonal price: " + strategy(price));

        strategy = DiscountCalculator.NoDiscount;
        Console.WriteLine("No discount price: " + strategy(price));
    }
}
