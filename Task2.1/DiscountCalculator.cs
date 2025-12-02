public delegate double DiscountStrategy(double price);

public static class DiscountCalculator
{
    public static double FestivalDiscount(double price) => price * 0.8;   // 20% off
    public static double SeasonalDiscount(double price) => price * 0.9;   // 10% off
    public static double NoDiscount(double price) => price;               // no discount

    public static double CalculateFinalPrice(double originalPrice,
                                             DiscountStrategy strategy)
        => strategy(originalPrice);
}
