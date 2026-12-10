using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace apollolinq
{
    internal class Program
    {
        static List<ApolloKuldetes> kuldetesek = new List<ApolloKuldetes>();
        static void Main(string[] args)
        {
            adatbeolvas();
            ///adadtkiir();
            //1.fealdat
            Console.WriteLine("\n1.feladat");
            kuldetesek.Select(x => x.Kuldetes).ToList().ForEach(w => Console.WriteLine(w));
            //2.fealdat
            Console.WriteLine("\n2.feladat");
            Console.WriteLine($"Sikeres küldetések száma: {kuldetesek.Count(x => x.Eredmeny == "Sikeres")}");
            //3.fealdat
            Console.WriteLine("\n3.feladat");
            kuldetesek.GroupBy(x => x.InditasDatum.Year).Select(x => new { ev = x.Key, db = x.Count() }).OrderByDescending(y => y.db).Take(1).ToList().ForEach(w => Console.WriteLine($"ev:{w.ev,-8} {w.db} db kuldetés"));

            var legtobb = kuldetesek.GroupBy(x => x.InditasDatum.Year).OrderByDescending(x => x.Count()).First();
            Console.WriteLine($"{legtobb.Key} {legtobb.Count()} db kuldetes");

            //4.fealdat
            Console.WriteLine("\n4.feladat");
            kuldetesek.Where(x => x.Eredmeny == "Sikertelen").ToList().ForEach(w => Console.WriteLine($"Kuldetes neve: {w.Kuldetes,-10} éve: {w.InditasDatum.Year}"));

            //5.fealdat
            Console.WriteLine("\n5.feladat");
            kuldetesek.Where(x => x.Focel.ToLower().Contains("holdraszállás")).ToList().ForEach(w => Console.WriteLine(w.Kuldetes));

            //6.fealdat
            Console.WriteLine("\n6.feladat");
            kuldetesek.SelectMany(x => x.Legenyseg).Distinct().ToList().ForEach(w => Console.WriteLine($"{w}"));
            Console.WriteLine($"Enyyi külömböző űrhajős vett réeszt a programba: {kuldetesek.SelectMany(x => x.Legenyseg).Distinct().Count()}");

            //7.feladat
            Console.WriteLine("\n7.feladat");
            kuldetesek.Where(x => x.Legenyseg.Contains("Neil Armstrong")).ToList().ForEach(w => Console.WriteLine($"Armstrong az {w.Kuldetes} kuldetésen(eken) volt"));

            //8.feladat
            Console.WriteLine("\n8.feladat");
            kuldetesek.Where(x => x.Focel.ToLower().Contains("hold")).ToList().ForEach(w => Console.WriteLine($"A Hold {w.Kuldetes} kuldetésen(eken) volt a cél"));

            //9.fealdat
            Console.WriteLine("\n9.feladat");
            kuldetesek.OrderBy(x => x.InditasDatum).ToList().ForEach(w => Console.WriteLine($"{w.Kuldetes,-10} {w.InditasDatum.Year} {w.InditasDatum.Month,-3} {w.InditasDatum.Day}"));

            //10.fealdat
            Console.WriteLine("\n10.feladat");
            kuldetesek.Where(x => x.Focel.ToLower().Contains("holdkomp")).SelectMany(x => x.Legenyseg).Distinct().ToList().ForEach(w => Console.WriteLine($"{w}"));

            //11.fealdat
            Console.WriteLine("\n11.feladat");
            kuldetesek.Where(x => x.Focel.ToLower().Contains("holdraszállás") && x.Eredmeny == "Sikeres").Take(1).ToList().ForEach(w => Console.WriteLine(w.Kuldetes));


            //12.fealdat
            Console.WriteLine("\n12.feladat");
            var pilotak = kuldetesek.SelectMany(x => x.Legenyseg).ToList();
            pilotak.GroupBy(x => x).Select(y => new { nev = y.Key, db = y.Count() }).ToList().ForEach(w => Console.WriteLine($"{w.nev} {w.db}"));

            //13.fealdat
            Console.WriteLine("\n13.feladat");
            kuldetesek.Where(x => x.Legenyseg.Count == 3).ToList().ForEach(w => Console.WriteLine($"{w.Kuldetes,-10} {string.Join(", ", w.Legenyseg)}"));

            //14.fealdat
            Console.WriteLine("\n14.feladat");
            kuldetesek.OrderBy(x => x.Eredmeny).ToList().ForEach(w => Console.WriteLine($"{w.Kuldetes,-10} {w.Eredmeny}"));

            //14.2
            Console.WriteLine();
            var csoportok = kuldetesek.GroupBy(x => x.Eredmeny);
            foreach (var csoport in csoportok)
            {
                Console.WriteLine(csoport.Key);
                foreach (var item in csoport)
                {
                    Console.WriteLine($"\t{item.Kuldetes}");
                }
            }

            //15.fealdat
            Console.WriteLine("\n15.feladat");
            kuldetesek.GroupBy(x => x.InditasDatum.Year)
                .Select(y => new
                {
                    ev = y.Key,
                    sikeres = y.Count(c => c.Eredmeny == "Sikeres"),
                    sikertelen = y.Count(c => c.Eredmeny == "Sikertelen")
                }).ToList().ForEach(w => Console.WriteLine($"{w.ev,-5} \n\tsikeres: {w.sikeres}\n\tsikertelen: {w.sikertelen}"));
                
            Console.ReadKey();
        }

            private static void adadtkiir()
            {
                foreach (var item in kuldetesek)
                {
                    Console.WriteLine($"{item.Legenyseg[0],-25}{item.Legenyseg[1],-25}{item.Legenyseg[2]}");
                }
            }

            private static void adatbeolvas()
            {
                try
                {
                    using (StreamReader olvas = new StreamReader("Apollo.txt"))
                    {
                        olvas.ReadLine();
                        while (!olvas.EndOfStream)
                        {
                            string[] sor = olvas.ReadLine().Split(';');
                            var egyKuldetes = new ApolloKuldetes(sor[0], DateTime.Parse(sor[1]), sor[2], sor[3], sor[4]);
                            kuldetesek.Add(egyKuldetes);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hiba! " + ex.Message);
                }
            }
        }
    } 