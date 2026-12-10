using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace expedicio
{
    internal class Program
    {
        static List<Adas> adasok = new List<Adas>();
        static void Main(string[] args)
        {
            adatbetolt();
            //adatkiir();

            //2.fealdat
            Console.WriteLine("\n2.feladat");
            Console.WriteLine($"Az első üzenet rögzítője: {adasok.First().RadioAmator}");
            Console.WriteLine($"Az utolsó üzenet rögzítője: {adasok.Last().RadioAmator}");

            //3.fealdat
            Console.WriteLine("\n3.feladat");
            adasok.Where(x => x.Uzenet.ToLower().Contains("farkas")).ToList().ForEach(k => Console.WriteLine($"{k.Nap}. nap {k.RadioAmator}. rádióamatőr"));

            //4.fealdat
            Console.WriteLine("\n4.feladat");
            adasok.GroupBy(x => x.Nap).Select(y=>new {nap=y.Key,db=y.Count()}).OrderBy(c=>c.nap).ToList().ForEach(k => Console.WriteLine($"{k.nap}. nap:  {(k.db==0?0:k.db)} rádióamatő"));

            //5.fealdat
            Console.WriteLine("\n5.feladat");
             
            using (StreamWriter iro = new StreamWriter("adaas.txt"))
            {
                int napszam = 1;
                char[] eredmeny = Enumerable.Repeat('#', 90).ToArray();

                var csoportNap = adasok.GroupBy(x => x.Nap).ToList();

                foreach (var napok in csoportNap)
                {
                    foreach (var egyNap in napok)
                    {
                        for (int i = 0; i < 90; i++)
                        {
                            if (egyNap.Uzenet[i] != '#')
                            {
                                eredmeny[i] = egyNap.Uzenet[i];
                            }
                        }
                    }
                    iro.WriteLine($"{napszam}. uzenet:{ String.Join("",eredmeny)}");
                    napszam++;
                }
            }

            //6.fealdat
            Console.WriteLine("\n6.feladat");
            szame("43/5");

            //7.fealdat
            Console.WriteLine("\n7.feladat");
            Console.WriteLine("Adja meg a nap sorszámát:");
            int napsor = int.Parse(Console.ReadLine());
            Console.WriteLine("Adja meg a rádióamatőr szorszámát:");
            int amator = int.Parse(Console.ReadLine());
            var vetel = adasok.FirstOrDefault(x => x.Nap == napsor && x.RadioAmator==amator);

            if (vetel==null)
            {
                Console.WriteLine("nincs ileny feljegyzés");
            }
            else
            {
                string elsoszo=vetel.Uzenet.Split(' ')[0];
                string[] szamok = elsoszo.Split('/');
                if (szame(szamok[0])&&szame(szamok[1])&&szamok.Length==2)
                {
                    int osszeg = int.Parse(szamok[0]) + int.Parse(szamok[1]);
                    Console.WriteLine($"a megfigylet efgyedek száma: {osszeg}");
                }
                else
                {
                    Console.WriteLine("nincs információ");
                }
            }
            Console.ReadKey();
        }

        private static bool szame(string szo)
        {
            bool valasz =true;
            for (int i = 0; i < szo.Length; i++)
            {
                if (szo[i]<'0' || szo[i]>'9')
                {
                    valasz = false;
                    
                }
            }
            return valasz;
        }

        private static void adatkiir()
        {
            foreach (var item in adasok)
            {
                Console.WriteLine(item.Nap +" "+ item.RadioAmator);
            }
        }

        private static void adatbetolt()
        {
            try
            {
                using (StreamReader olvas = new StreamReader("veetel.txt"))
                {
                    while (!olvas.EndOfStream)
                    {
                        string[] sor = olvas.ReadLine().Split(' ');
                        int nap = int.Parse(sor[0]);
                        int amator = int.Parse(sor[1]);
                        string uzenet=olvas.ReadLine();
                        var egyAdas= new Adas(nap, amator, uzenet);
                        adasok.Add(egyAdas);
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
