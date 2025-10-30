using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Сложение: {Calculator.Add(12, 9)}");
            Console.WriteLine($"Вычитание: {Calculator.Subtract(24, 8)}");
            Console.WriteLine($"Умножение: {Calculator.Multiply(7, 6)}");
            Console.WriteLine($"Деление: {Calculator.Divide(20, 5)}");
            Console.WriteLine($"Деление на 0: {Calculator.Divide(20, 0)}");
            Console.ReadKey();
        }
    }
}
