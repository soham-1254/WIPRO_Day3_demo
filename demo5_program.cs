using System;
using System.Text; 

namespace CSharpBasics
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int a = 10;
            int b = a; 
            b = 20; 
            Console.WriteLine($"Value Types: a = {a}, b = {b}"); 

            string greeting1 = "Hello";
            string greeting2 = greeting1;
        
            greeting1 += " World"; 
            
            Console.WriteLine($"\nString Immutability:");
            Console.WriteLine($"greeting1: {greeting1}");
            Console.WriteLine($"greeting2: {greeting2}"); 

            StringBuilder sb = new StringBuilder("Learning");
            
            sb.Append(" C#");
            sb.Append(" is fun!");
            
            Console.WriteLine($"\nStringBuilder Result: {sb.ToString()}");
        }
    }
}