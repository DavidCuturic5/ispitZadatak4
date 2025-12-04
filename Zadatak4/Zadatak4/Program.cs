using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int faktorijel = 1;

            Console.Write("Unesite n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                faktorijel = faktorijel * i;
            }
            Console.WriteLine("Faktorijel broja " + n + " je " + faktorijel);
            Console.ReadKey();
        }


    }
}

