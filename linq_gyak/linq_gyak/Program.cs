using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQalapok
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int> { 12, 45, 27, 33, 9, 11, 21, 31, 68, 41 };
            //LINQ függvények

            //MIN
           var minimum=szamok.Min();
            Console.WriteLine($"Minimum: {minimum}");

            //MAX
            var max=szamok.Max();
            Console.WriteLine($"Maximum: {max}");

            //AVERAGE
            var atlag=szamok.Average();
            Console.WriteLine($"Átlag: {atlag:F2}");

            //az átlagot meghaladó számok kiirása
            List<int> nagyobbAtlag = szamok.Where(x=>x>atlag).ToList();
            Console.WriteLine($"Az átlagnál nagyobbak: {string.Join(" ", nagyobbAtlag)}");
            
            //SUM
            var osszeg=szamok.Sum();
            Console.WriteLine($"Összeg: {osszeg}");

            //páros számok összege
            int parosOsszeg = szamok.Where(x => x % 2 == 0).Sum();
            Console.WriteLine($"Páros számok összege: {parosOsszeg}");
            
            //negatív számok átlaga
            var paratlanAtlag = szamok.Where(x=>x%2==1).Average();
            var negativAtlag = szamok.Where(x=>x<0).DefaultIfEmpty(0).Average();
            Console.WriteLine($"A páratlan számok átlaga: {paratlanAtlag:F2}");
            Console.WriteLine($"A negatívok átlaga: {negativAtlag:F2}");
            
            //WHERE
            List<int> parosSzamok = szamok.Where(x=>x%2==0).ToList();
            Console.Write("Páros számok: ");
            foreach (var item in parosSzamok)
            {
                Console.Write(item+" ");
            }
            
            //ORDER BY
            //növekvő sorrend
            List<int> rendezett = szamok.OrderBy(x=>x).ToList();
            Console.WriteLine($"\nRendezett lista: {string.Join(" ", rendezett)}");
            
            //csökkenő sorrend
            List<int> rendezettCsokkeno = szamok.OrderByDescending(x => x).ToList();
            Console.WriteLine($"Rendezett lista csökkenőben: {string.Join(" ", rendezettCsokkeno)}");
            //a három legnagyobb érték( Take() - függvény )
            
            List<int> haromLegnagyobb = szamok.OrderByDescending(x => x).Take(3).ToList();
            Console.WriteLine($"Három legnagyobb elem: {string.Join(" ", haromLegnagyobb)}");
            //a legnagyobb elem indexe elemi algoritmussal
            int maximum = szamok[0];
            int maxIndex = 0;
            for (int i = 1; i < szamok.Count; i++)
            {
                if (szamok[i] > maximum)
                {
                    maximum = szamok[i];
                    maxIndex = i;
                }
            }
            Console.WriteLine($"A legnagyobb elem: {maximum}, indexe: {maxIndex}");
            //a legnagyobb elem indexe LINQ-val #1
            int legnagyobbIndex = szamok.IndexOf(szamok.Max());
            Console.WriteLine($"A legnagyobb elem: {szamok.Max()}, indexe: {legnagyobbIndex}");
            //a legnagyobb elem indexe LINQ-val #2
            int legnagyobbindex2 = szamok.Select((elem, index) => new { elem, index })
                .OrderByDescending(x => x.elem).First().index;
            Console.WriteLine($"A legnagyobb elem: {szamok.Max()}, indexe: {legnagyobbindex2}");
            int legnyagyobbIndex3 = szamok.FindIndex(x=>x==szamok.Max());
            Console.WriteLine($"A legnagyobb elem: {szamok.Max()}, indexe: {legnyagyobbIndex3}");
            //SELECT
            //számok négyzetté alakítása
            List<int> szamokNegyzete = szamok.Select(x=>x*x).ToList();
            Console.WriteLine($"A számok négyzete: {string.Join(" ", szamokNegyzete)}");

            //a listaelemek számjegyeinek az összege (nem általános eset!)
            List<int> szamjegyOsszeg =szamok.Select(x=>x/10+x%10).ToList();
            Console.WriteLine($"A számjegyek összege: {string.Join(" ", szamjegyOsszeg)}");
            
            Console.ReadKey();
        }

    }
}
