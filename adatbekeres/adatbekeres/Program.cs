using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adatbekeres
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Alma 1kg ára: ");
            int kg = int.Parse(Console.ReadLine());
            Console.Write("Hány kg veszel: ");
            int kgvesz = int.Parse(Console.ReadLine());

            Console.WriteLine($"Ennyi koronát fizetsz: {kg*kgvesz}");

            Console.ReadKey();
        }
    }
}
