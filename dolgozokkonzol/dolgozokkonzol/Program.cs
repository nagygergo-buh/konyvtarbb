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
            double Jutalomatlag=dolgozok.Average(x=> x.Fizetes);
            Console.WriteLine($"A jutalmak összege: {Jutalomatlag:f0}");
            //3.feladat
            var recskiDolgozo = dolgozok.Where(x => x.Telepules=="Recsk");
            foreach (var item in recskiDolgozo)
            {
                Console.WriteLine(item.Nev);
            }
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
                using (StreamReader olvas = new StreamReader("dolgozok.txt"))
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
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
           
        }
    }
}
