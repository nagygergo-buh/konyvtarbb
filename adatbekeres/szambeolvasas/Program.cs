using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szambeolvasas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg az első számot: ");
            int szam1 = int.Parse(Console.ReadLine());

            Console.Write("Add meg a második számot: ");
            int szam2 = int.Parse(Console.ReadLine());
            Console.WriteLine();

            int szam3 = szam1 / szam2;

            Console.WriteLine($"{szam1}:{szam2}={szam3} a maradék {szam1/szam2}");

            Console.ReadKey();
        }
    }
}
