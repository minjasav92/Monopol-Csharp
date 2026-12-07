using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Monopol
{
    class Polje
    {
        public int Cena { get; set; }
        public string Vrsta { get; set; }
        public int Indeks { get; set; }
        public string Naziv {  get; set; }
        public Igrac Vlasnik { get; set; }
        public int CenaKucaIHotela { get; set; }
        public int[] SveCeneRente { get; set; }
        public int CenaRente { get; set; }
        public int PrvaCenaRente { get; set; }
        public int BrojKuca { get; set; } = 0;
        public int BrojHotela { get; set; } = 0;
        public Color Boja { get; set; }

        public Polje (int indeks, string naziv, string vrsta, int cena, int[] sveCeneRente)
        {
            Indeks = indeks;
            Naziv = naziv;
            Vrsta = vrsta;
            Cena = cena;
            SveCeneRente = sveCeneRente;
            CenaRente = sveCeneRente[0];
            PrvaCenaRente = sveCeneRente[0];
            if (vrsta == "Nekretnina") CenaKucaIHotela = (indeks / 10 + 1) * 50;//za prvih deset je 50, 10-20 je 100 itd.
            
        }
        public Polje(int indeks, string naziv, string vrsta, int cena, int[] sveCeneRente, Color boja)
        {
            Indeks = indeks;
            Naziv = naziv;
            Vrsta = vrsta;
            Cena = cena;
            SveCeneRente = sveCeneRente;
            CenaRente = sveCeneRente[0];
            PrvaCenaRente = sveCeneRente[0];
            if (vrsta == "Nekretnina") CenaKucaIHotela = (indeks / 10 + 1) * 50;
            Boja = boja;
        }
   
        public void Naplati(Igrac igrac)
        {
            igrac.Novac -= CenaRente;
            Vlasnik.Novac += CenaRente;
        }
        public void DodajKucicu(int novaCenaRente)
        {
            BrojKuca++;
            CenaRente = novaCenaRente;
            Vlasnik.Novac -= CenaKucaIHotela;
        }
        public void DodajHotel(int novaCenaRente)
        {
            BrojHotela++;
            CenaRente = novaCenaRente;
            Vlasnik.Novac -= CenaKucaIHotela;
        }
    }
}
