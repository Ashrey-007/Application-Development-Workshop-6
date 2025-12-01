using System;
using Task_2;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Calculate ===");
        
        var calculator = new Calculator();

        Calculate addDelegate = calculator.Add;
        Calculate subtractDelegate = calculator.Subtract;

        Console.WriteLine("Add: " + addDelegate(10, 5));
        Console.WriteLine("Subtract: " + subtractDelegate(10, 5));

        Console.WriteLine("\n=== Discount Service ===");
        var discountService = new DiscountService();

        DiscountStrategy festival = discountService.FestivalDiscount;
        DiscountStrategy seasonal = discountService.SeasonalDiscount;
        DiscountStrategy none = discountService.NoDiscount;

        double price = 1000;

        Console.WriteLine($"Festival Discount: {festival(price)}");
        Console.WriteLine($"Seasonal Discount: {seasonal(price)}");
        Console.WriteLine($"No Discount: {none(price)}");

        
        Console.WriteLine("\n=== Final Price ===");

        var fp = new FinalPriceService();

        Console.WriteLine("Final (Festival): " + fp.CalculateFinalPrice(2000, festival));
        Console.WriteLine("Final (Seasonal): " + fp.CalculateFinalPrice(2000, seasonal));
        Console.WriteLine("Final (No Discount): " + fp.CalculateFinalPrice(2000, none));
        
        
        Console.WriteLine("\n=== 30% Off ===");

        Console.WriteLine(
            "Final (30%): " +
            fp.CalculateFinalPrice(price, price => price - (price * 0.3)));
    }
}
