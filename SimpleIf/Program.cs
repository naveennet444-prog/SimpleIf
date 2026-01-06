using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleIf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Simple if : If condition is true it executes the If block. Otherwise it will come out of the loop.
               Syntax : If (condition) 
                        { 
                          Statements; 
                        }   */
            int a, b;
            Console.Write("Enter a value : ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Enter b value : ");
            b = int.Parse(Console.ReadLine());
            if(a>b)
            {
                Console.WriteLine("a is greater");
            }
            Console.ReadLine();

        }
    }
}
