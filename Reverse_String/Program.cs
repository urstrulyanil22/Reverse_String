using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.WriteLine("Enter a String to reverse:");
            string input  = Console.ReadLine();

            string reversed="";
            for(int i = input.Length - 1; i >=0; i--)
            {
                reversed += input[i];
            }
            Console.WriteLine("Original string:" + input);
            Console.WriteLine("reversed string:" + reversed);
            Console.ReadLine();
        }
    }
}
