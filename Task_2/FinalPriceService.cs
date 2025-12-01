namespace Task_2;

public class FinalPriceService
{
    public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);
}
