using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolgozoProjekt
{
    public class Dolgozo
    {
        public string Keresztnev { get; set; }
        public string Vezeteknev { get; set; }
        public string Nem { get; set; }
        public int Eletkor { get; set; }
        public int Fizetes { get; set; }

        public Dolgozo(string keresztnev, string vezeteknev, string nem, int eletkor, int fizetes)
        {
            Keresztnev = keresztnev;
            Vezeteknev = vezeteknev;
            Nem = nem;
            Eletkor = eletkor;
            Fizetes = fizetes;
        }
    }
}
