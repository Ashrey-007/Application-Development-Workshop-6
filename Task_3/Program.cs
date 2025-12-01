using System;

class Program
{
    static void Main()
    {
        NumberProcessor np = new NumberProcessor();

        int[] nums = { 3, 8, 12, 5, 19, 24 };

        Console.WriteLine("Even Numbers:");
        np.ProcessNumbers(nums, n => n % 2 == 0);  

        Console.WriteLine("\nNumbers Greater Than 10:");
        np.ProcessNumbers(nums, n => n > 10);      
    }
}