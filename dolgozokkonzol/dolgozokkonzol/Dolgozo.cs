using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgozokkonzol
{
    internal class Dolgozo
    {
        public Dolgozo(byte azonosito, string nev, string anyjaneve, string telepules, string cim, int fizetes, int jutalom, DateTime belepes, DateTime születes, string születes_helye)
        {
            Azonosito = azonosito;
            Nev = nev;
            Anyjaneve = anyjaneve;
            Telepules = telepules;
            Cim = cim;
            Fizetes = fizetes;
            Jutalom = jutalom;
            Belepes = belepes;
            Születes = születes;
            Születes_helye = születes_helye;
        }

        //Azonosító;Név;Anyjaneve;Település;Cím;Fizetés;Jutalom;Belépés;Születés;Születés helye
        public byte Azonosito { get; set; }
        public string Nev { get; set; }
        public string Anyjaneve { get; set; }
        public string Telepules { get; set; }
        public string Cim { get; set; }
        public int Fizetes { get; set; }
        public int Jutalom { get; set; }
        public DateTime Belepes { get; set; }
        public DateTime Születes { get; set; }
        public string Születes_helye { get; set; }
    }
}
