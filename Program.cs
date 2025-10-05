using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace home4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите положительное целое число N: ");
            int N = Convert.ToInt32(Console.ReadLine());

            for (int i = N; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
        }
    }
}