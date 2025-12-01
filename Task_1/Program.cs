using System;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle r1 = new Rectangle();

            // Assign values
            r1.Length = 10;
            r1.Breadth = 5;

            // Display outputs
            Console.WriteLine("Rectangle Details:");
            Console.WriteLine(r1.ShowDetails());
            Console.WriteLine($"Area: {r1.GetArea()}");
            Console.WriteLine($"Perimeter: {r1.GetParameter()}");

            Console.ReadLine();
        }
    }
}