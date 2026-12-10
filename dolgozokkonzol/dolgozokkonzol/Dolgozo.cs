using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgozokkonzol
{
    internal class Dolgozo
    {
        public Dolgozo(int azonosito, string nev, string anyjaneve, string telepules, string cim, int fizetes, int jutalom, DateTime belepes, DateTime szuletes, string szuletes_helye)
        {
            Azonosito = azonosito;
            Nev = nev;
            Anyjaneve = anyjaneve;
            Telepules = telepules;
            Cim = cim;
            Fizetes = fizetes;
            Jutalom = jutalom;
            Belepes = belepes;
            Szuletes = szuletes;
            Szuletes_helye = szuletes_helye;
        }

        //Azonosító;Név;Anyjaneve;Település;Cím;Fizetés;Jutalom;Belépés;Születés;Születés helye
        public int Azonosito { get; set; }
        public string Nev { get; set; }
        public string Anyjaneve { get; set; }
        public string Telepules { get; set; }
        public string Cim { get; set; }
        public int Fizetes { get; set; }
        public int Jutalom { get; set; }
        public DateTime Belepes { get; set; }
        public DateTime Szuletes { get; set; }
        public string Szuletes_helye { get; set; }
    }
}
