using System;

class Program
{
    static void Main(string[] args)
    {
        double originalPrice = 1000.0;

        // 2.2 – call with all discount methods
        Console.WriteLine("Festival: " +
            DiscountCalculator.CalculateFinalPrice(
                originalPrice, DiscountCalculator.FestivalDiscount));

        Console.WriteLine("Seasonal: " +
            DiscountCalculator.CalculateFinalPrice(
                originalPrice, DiscountCalculator.SeasonalDiscount));

        Console.WriteLine("No discount: " +
            DiscountCalculator.CalculateFinalPrice(
                originalPrice, DiscountCalculator.NoDiscount));

        // 2.3 – call with lambda (30% off)
        Console.WriteLine("Lambda 30% off: " +
            DiscountCalculator.CalculateFinalPrice(
                originalPrice, price => price * 0.7));
    }
}
