using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project1_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float num1;
            float num2;
            string operation;
            float answer;
            Console.WriteLine("Welcome to the Calculator Program!");
            Console.Write("Please enter the first number:");

            num1= float.Parse(Console.ReadLine());

            Console.Write("Please enter the second number:");

            num2 =float.Parse(Console.ReadLine());
            Console.WriteLine("Please select an operation from the following list:");

            Console.Write("a for addition , s for subtraction , m for multiplication , and d for devision : ");
            operation =Console.ReadLine().ToLower();
            if(operation == "a")
            {
              Console.WriteLine( answer = (num1 + num2));
                
            }
            else if (operation == "s")
            {
                Console.WriteLine(answer = (num1 - num2));

            }
            else if (operation == "m")
            {
                Console.WriteLine(answer = (num1 * num2));

            }
            else if (operation == "d")
            {
                Console.WriteLine(answer = (num1 / num2));
            }
            
            else
            {
                if(num2 == 0 && operation == "d")
                {
                    Console.WriteLine("Error: Division by zero is not allowed.");
                }
                Console.WriteLine("Invalid operation selected.");
            }   


            Console.ReadLine();
        }
    }
}
