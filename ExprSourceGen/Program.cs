using System;
using System.Linq.Expressions;

namespace ExprSourceGen
{
    public class MyClass
    {
        public int X { get; set; }
    }

    internal static class Program
    {
        private static void Main()
        {
            var a = new MyClass { X = 5 };
            var b = new MyClass { X = -3 };

            // Use expression
            var expr = Filters.IsPositive.Not();
            var isPositive = Filters.IsPositive;
            var isNegative = Filters.IsNegative.Not();
            Console.WriteLine($"IsPositive a: {isPositive.Compile()(a)}");
            Console.WriteLine($"Gen IsPositive a: {Filters.IsPositiveFunc(a)}");
            Console.WriteLine($"Gen IsNegative a: {Filters.IsNegativeFunc(a)}");

            Console.WriteLine($"IsNegative b: {isNegative.Compile()(a)}");
            Console.WriteLine($"Gen IsPositive b: {Filters.IsPositiveFunc(b)}");
            Console.WriteLine($"Gen IsNegative b: {Filters.IsNegativeFunc(b)}");

            System.Console.WriteLine($"IsPositiveOrNegative a: {Filters.IsPositiveOrNegative.Compile()(a)}");
            System.Console.WriteLine($"Gen IsPositiveOrNegative a: {Filters.IsPositiveOrNegativeFunc(a)}");
            System.Console.WriteLine($"IsPositiveAndNegative a: {Filters.IsPositiveAndNegative.Compile()(a)}");
            System.Console.WriteLine($"Gen IsPositiveAndNegative a: {Filters.IsPositiveAndNegativeFunc(a)}");
        }
    }
}
 
