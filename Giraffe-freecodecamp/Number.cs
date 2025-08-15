using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe_freecodecamp
{
    internal class Number
    {
        public void Show()
        {
            Console.WriteLine("Number, operator");

            // operators
            int num1 = 6;
            int num2 = 3;
            Console.WriteLine(num1 + num2); // Addition
            Console.WriteLine(num1 - num2); // Subtraction
            Console.WriteLine(num1 * num2); // Multiplication
            Console.WriteLine(num1 / num2); // Division
            Console.WriteLine(num1 % num2); // Modulus (remainder)
            Console.WriteLine(num1 + 10); // Increment by 10
            Console.WriteLine(num1 - 10); // Decrement by 10
            Console.WriteLine(num1++); // Post-increment
            Console.WriteLine(num1); // Value after post-increment
            Console.WriteLine(++num1); // Pre-increment
            Console.WriteLine(num1--); // Post-decrement
            Console.WriteLine(num1); // Value after post-decrement
            Console.WriteLine(--num1); // Pre-decrement
            Console.WriteLine(num1); // Final value of num1

            Console.WriteLine("\nMath Functions");

            double num = 3.14;
            Console.WriteLine(num);
            Console.WriteLine(Math.Abs(-40)); // Absolute value
            Console.WriteLine(Math.Pow(2, 3)); // 2^3
            Console.WriteLine(Math.Sqrt(36)); // Square root
            Console.WriteLine(Math.Max(4, 90)); // Maximum
            Console.WriteLine(Math.Min(4, 90)); // Minimum
            Console.WriteLine(Math.Round(4.5)); // Round to nearest integer
        }
    }
}
