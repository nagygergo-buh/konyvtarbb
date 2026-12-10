using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace dolgozokkonzol
{
    internal class Program
    {
        static List<Dolgozo> dolgozok = new List<Dolgozo>();
        static void Main(string[] args)
        {
            Adatbeolvas();
            //Adatkiir();
            //1.feladat
            int Jutalomosszeg = dolgozok.Sum(x => x.Fizetes);
            Console.WriteLine($"A jutalmak összege: {Jutalomosszeg}");
            //2.feladat
            double Fizetesatlag = dolgozok.Average(x => x.Fizetes);
            Console.WriteLine($"A jutalmak összege: {Fizetesatlag:f0}");
            //3.feladat
            var recskiDolgozo = dolgozok.Where(x => x.Telepules == "Recsk");
            foreach (var item in recskiDolgozo)
            {
                Console.WriteLine(item.Nev);
            }
            bool vanRecski = dolgozok.Any(x => x.Telepules == "Recsk");
            Console.WriteLine(vanRecski ? "Van recski dolgozó" : "Nincs Recski dolgozó");

            //4.feladat
            var Tataalberlet = dolgozok.Count(x => x.Telepules == "Tata");
            Console.WriteLine("Tatán " + Tataalberlet + " dolgozo van");

            //5.feladat
            dolgozok.ForEach(w => Console.WriteLine($"{w.Nev,-20} - {w.Fizetes}"));

            //6.feladat
            //1.mpdszer
            var legmagasabbfizetes = dolgozok.OrderByDescending(x => x.Fizetes).Take(1);
            foreach (var item in legmagasabbfizetes)
            {
                Console.WriteLine(item.Nev + " " + item.Fizetes);
            }
            //2.módszer .MaxBy()nvrm
            //var maxFizu=dolgozok.Max(x=>x.Fizetes);
            var maxfizuindex = dolgozok.FindIndex(x => x.Fizetes == dolgozok.Max(y => y.Fizetes));
            Console.WriteLine(dolgozok[maxfizuindex].Nev + " " + dolgozok[maxfizuindex].Telepules);

            //7.feladat
            Console.WriteLine();
            dolgozok.Where(x => x.Fizetes > Fizetesatlag).ToList().ForEach(w => Console.WriteLine($"Neve: {w.Nev} Fizetese:{w.Fizetes}"));

            //8.feladat
            var legidosebb = dolgozok.OrderBy(x => x.Szuletes.Year).Take(1);
            foreach (var item in legidosebb)
            {
                Console.WriteLine(item.Nev + item.Szuletes.Year);
            }
            //dolgozok.Where(x=>x.Szuletes==dolgozok.OrderBy(y=>y.Szuletes))

            //9.fealadat
            Console.WriteLine("\n9.feladat:");
            dolgozok.Where(x => x.Belepes.Year >= 2000).ToList().ForEach(w => Console.WriteLine($"{w.Nev,-25} {w.Belepes.Year}-{w.Belepes.Month}-{w.Belepes.Day}"));

            //10.fealadat
            Console.WriteLine("\n10.feladat:");
            Console.WriteLine($"Az osszes dolgozó fizetése: {dolgozok.Sum(x => x.Fizetes)}Ft");
            //11.fealadat
            Console.WriteLine("\n11.feladat:");
            dolgozok.Where(x => x.Anyjaneve.Contains("Eszter")).ToList().ForEach(w => Console.WriteLine(w.Nev));

            //12.fealadat
            Console.WriteLine("\n12.feladat:");
            dolgozok.OrderByDescending(x => x.Fizetes).Take(5).ToList().ForEach(w => Console.WriteLine(w.Nev + " - " + w.Fizetes));

            //13.feladat
            Console.WriteLine("\n13.feladat:");
            dolgozok.Where(x => x.Jutalom > 0).ToList().ForEach(w => Console.WriteLine($"{w.Nev,-20} {w.Telepules,-20} {w.Jutalom}"));

            //14.feladat
            Console.WriteLine("\n14.feladat:");
            var telepulesek = dolgozok.GroupBy(x => x.Telepules).Count();
            Console.WriteLine("telepulesek száma: " + telepulesek);

            Console.WriteLine("Telepules szám: " + dolgozok.Select(x => x.Telepules).Distinct().Count());

            //15.feladat
            Console.WriteLine("\n15.feladat:");
            dolgozok.GroupBy(x => x.Telepules).Select(x => new { telep = x.Key, db = x.Count() }).ToList().ForEach(w => Console.WriteLine($"{w.telep,-20}{w.db}"));

            //16.feladat
            Console.WriteLine("\n16.feladat:");
            Console.WriteLine(dolgozok.Any(x => x.Cim.Contains("utca")) ? "Van olyan dolgozo" : "nincs olyan dolgozó");

            //17.feladat
            Console.WriteLine("\n17.feladat:");
            dolgozok.Where(x => x.Fizetes > 600000 && x.Jutalom > 0).ToList().ForEach(k => Console.WriteLine($"{k.Nev,-25}{k.Fizetes,-10}{k.Jutalom}"));

            //18.feladat
            Console.WriteLine("\n18.feladat:");
            //dolgozok.OrderBy(x => x.Belepes).ToList().ForEach(k => Console.WriteLine(k.Nev + "-" + k.Belepes));

            var legkesobb = dolgozok.Max(x => x.Belepes);
            dolgozok.Where(x => x.Belepes == legkesobb).ToList().ForEach(k => Console.WriteLine(k.Nev + "-" + k.Belepes.Year + "-" + k.Belepes.Month + "-" + k.Belepes.Day));

            //19.feladat
            Console.WriteLine("\n19.feladat:");
            dolgozok.ForEach(k => Console.WriteLine($"{k.Nev,-25}{DateTime.Now.Year - k.Szuletes.Year} éves"));
            dolgozok.Select(x => new {nev=x.Nev,eletkor=DateTime.Now.Year-x.Szuletes.Year}).ToList().ForEach(k => Console.WriteLine(k.nev+" "+k.eletkor));

            //22.feladat
            Console.WriteLine("\n22.feladat:");


            Console.ReadKey();
        }

        private static void Adatkiir()
        {
            try
            {
                foreach (var item in dolgozok)
                {
                    Console.WriteLine($"{item.Fizetes}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
           
        }

        private static void Adatbeolvas()
        {
            try
            {
                dolgozok = File.ReadAllLines("dolgozok.txt").Skip(1).Select(sor => sor.Split(';')).Select(adat => new Dolgozo(int.Parse(adat[0]), adat[1], adat[2], adat[3], adat[4], int.Parse(adat[5]), int.Parse(adat[6]), DateTime.Parse(adat[7]), DateTime.Parse(adat[8]), adat[9])).ToList();

                /*using (StreamReader olvas = new StreamReader("dolgozok.txt"))
                {
                    olvas.ReadLine();
                    while (!olvas.EndOfStream)
                    {
                        string[] sor = olvas.ReadLine().Split(';');
                        var egyDolgozo = new Dolgozo(byte.Parse(sor[0])
                            , sor[1]
                            , sor[2]
                            , sor[3]
                            , sor[4]
                            , int.Parse(sor[5])
                            , int.Parse(sor[6])
                            , DateTime.Parse(sor[7])
                            , DateTime.Parse(sor[8])
                            , sor[9]);
                        dolgozok.Add(egyDolgozo);
                    }
                }*/
                
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
           
        }
    }
}
