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
        public int CenaRente { get; set; }
        public int BrojKuca { get; set; } = 0;
        public int BrojHotela { get; set; } = 0;
        public Color Boja { get; set; }

        public Polje (int indeks, string naziv, string vrsta, int cena)
        {
            Indeks = indeks;
            Naziv = naziv;
            Vrsta = vrsta;
            Cena = cena;//dodace se i vlasnik kasnije
            if(naziv == "Nekretnina") CenaKucaIHotela = (indeks / 10 + 1) * 50;//za prvih deset je 50, 10-20 je 100 itd.
            
        }
        public Polje(int indeks, string naziv, string vrsta, int cena, Color boja)
        {
            Indeks = indeks;
            Naziv = naziv;
            Vrsta = vrsta;
            Cena = cena;//dodace se i vlasnik kasnije
            if (naziv == "Nekretnina") CenaKucaIHotela = (indeks / 10 + 1) * 50;
            Boja = boja;
        }
        void NacrtajKarticu(Graphics g, int x, int y)
        {
            Pen olovka = new Pen(Color.Black, 10);
            Brush cetka = new SolidBrush(Color.White);
            g.FillRectangle(cetka, x, y, 60, 100);
            g.DrawRectangle(olovka, x, y, 60, 100);
            cetka = new SolidBrush(Boja);
            g.FillRectangle(cetka, x - 3, y / 4 - 3, 57, 97);
            Font font = new Font("Agerian", 9);
            g.DrawString(Naziv, font, new SolidBrush(Color.Black), 10 + x, y + 10);//dodati rente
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
