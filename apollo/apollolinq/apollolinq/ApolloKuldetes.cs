using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace apollolinq
{
    internal class ApolloKuldetes
    {
        public ApolloKuldetes(string kuldetes, DateTime inditasDatum, string focel, string eredmeny, string legenyseg)
        {
            Kuldetes = kuldetes;
            InditasDatum = inditasDatum;
            Focel = focel;
            Eredmeny = eredmeny;
            Legenyseg = legenyseg.Split(',').Select(x=>x.Trim()).ToList();
        }

        /*Küldetés;Indítás dátuma;Fő cél;Eredmény;Legénység
pollo 1;1967.február.21.;Első emberes repülés, földi teszt;Sikertelen;Virgil 'Gus' Grissom, Edward White, Roger B. Chaffee*/
        public string Kuldetes { get; set; }
        public DateTime InditasDatum { get; set; }
        public string Focel { get; set; }
        public string Eredmeny { get; set; }
        public List<string> Legenyseg { get; set; }
    }
}
