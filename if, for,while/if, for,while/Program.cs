using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if__for_while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            Console.WriteLine("peleas choose a number");
            Console.WriteLine();
            Console.WriteLine("1. stars");
            Console.WriteLine();
            Console.WriteLine("2. try 3n+1");
            Console.WriteLine();
            Console.WriteLine("3. chnege numbers to binery");
            Console.WriteLine();
            a = int.Parse(Console.ReadLine());
            switch (a)
            {

                case 1:
                    Console.Clear();

                    for (int i = 5; i >= 1; i--)
                    {
                        Console.WriteLine();

                        for (int j = 1; j <= i; j++)
                        {
                            Console.Write("*");
                        }

                    }

                    break;
                case 2:

                    Console.Clear();
                    Console.WriteLine("enter a number ");
                    int n = int.Parse(Console.ReadLine());
                    Console.Clear();
                    while (n != 1)
                    {
                        if (n % 2 == 0)
                        {
                            n /= 2;
                            Console.Write("  " + n);
                        }
                        else
                        {
                            n = n * 3 + 1;
                            Console.Write("  " + n);

                        }
                    }
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("enter a number ");
                    int num, s, b = 1, sum = 0;
                    num = int.Parse(Console.ReadLine());
                    while (num != 0)
                    {
                        s = num % 2;
                        sum += s * b;
                        num /= 2;
                        b *= 10;
                    }
                    Console.Write(sum);
                    break;
                default:
                    Console.WriteLine(" enter a number between 1 - 3");
                    break;
            }
            Console.ReadKey();
        }
    }
}
