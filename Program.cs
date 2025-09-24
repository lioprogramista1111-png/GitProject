using System;

namespace GitPracticeProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Git Practice Project!");
            Console.WriteLine("This is a simple C# console application.");
            
            // Simple calculator functionality
            Calculator calc = new Calculator();
            
            Console.WriteLine($"5 + 3 = {calc.Add(5, 3)}");
            Console.WriteLine($"10 - 4 = {calc.Subtract(10, 4)}");
            Console.WriteLine($"6 * 7 = {calc.Multiply(6, 7)}");
            Console.WriteLine($"15 / 3 = {calc.Divide(15, 3)}");
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
