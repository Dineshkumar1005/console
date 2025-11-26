using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;  


namespace ConsoleApp1
{
    public class Maths
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int result = Maths.Add(5, 10);
            Console.WriteLine($"The sum  value is: {result}");
        }
    }
}