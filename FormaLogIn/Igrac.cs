using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
namespace Monopol
{
    class Igrac
    {
        string ime;
        string figurica;
        Image slikaFigurice;
        int indexIgraca;
        Polje trenutnoPolje;
        static int brojIgraca = 0;
        int novac;
        List<Polje> nekretnine;
        List<Kartica> kartice;
        List<Polje> setNekretnina;
    
        public Igrac(string ime, string figurica, Image slikaFigurice)
        {
            this.ime = ime;
            this.figurica = figurica;
            this.slikaFigurice = slikaFigurice;
            indexIgraca = ++brojIgraca;
            novac = 1500;
            UZatvoru = false;
            KrugUZatvoru= 0;
            kartice = new List<Kartica>();
            setNekretnina = new List<Polje>();
            nekretnine = new List<Polje>();
        }
     
        public string Figurica
        {
            get { return figurica; }
            set { figurica = value; }
        }
        public int Pozicija { get; set; } = 0;
        public PictureBox Pbx { get; set; }        
        public int Index { get { return indexIgraca; } }
        public string Ime { get { return ime; } }
        public Image SlikaFigurice
        {
            get { return slikaFigurice; }
            set { slikaFigurice = value; }
        }
        public List<string> Info
        {
            get
            {
                List<string> info = new List<string>();
                info.Add(indexIgraca.ToString());
                info.Add(ime);
                info.Add(figurica);
                return info;
            }
        }
        public bool[] SetoviPolja { get; set; }

        public List<Polje> Nekretnine
        {
            get { return nekretnine; }
        }
        public Polje TrenutnoPolje { get { return trenutnoPolje; } set { trenutnoPolje = value; } }
        public int Novac { get { return novac; } set { novac = value; } }
        public bool UZatvoru { get; set; }
        public int KrugUZatvoru { get; set; }
        public List<Polje> SetNekretnina {get { return setNekretnina; }}
        public List<Kartica> Kartice
        {
            get { return kartice; }//moze bez set-a jer vraca referencu na listu i onda moze da se dodaju elementi i sa get
        }
        public int UkupanBrojKuca
        {
            get 
            {
                int brKuca = 0;
                foreach(Polje p in nekretnine)
                {
                    brKuca += p.BrojKuca;
                }
                return brKuca;
            }
        }
        public int UkupanBrojHotela
        {
            get
            {
                int brHotela = 0;
                foreach (Polje p in nekretnine)
                {
                    brHotela += p.BrojHotela;
                }
                return brHotela;
            }
        }
        public bool NemaPara { get; set; }
        public bool KupiPolje(Polje polje, List<Polje> poljaIsteBoje)
        {
            if (novac < polje.Cena)
            {
                novac -= polje.Cena;
                return false;
            }
            novac -= polje.Cena;
            if(nekretnine == null)
            {
                nekretnine = new List<Polje>();
            }
            nekretnine.Add(polje);
            polje.Vlasnik = this;

            //provera da li sada igrac ima ceo set polja
            bool proslaPetlja = true;
            foreach (Polje p in poljaIsteBoje)
            {
                if (p.Vlasnik != polje.Vlasnik)
                {
                    proslaPetlja = false; 
                    break;
                }
            }
            if(polje.Vrsta == "Stanica") //renta za stanice se povecava za svaku novu stanicu koju posedujes
            {
                int novaRenta = polje.PrvaCenaRente;
                foreach (Polje p in poljaIsteBoje) 
                {
                    if (p.Vlasnik == polje.Vlasnik && p != polje)
                    {
                        p.CenaRente *= 2;
                        novaRenta = p.CenaRente;
                    }
                }
                polje.CenaRente = novaRenta;
            }
            else if(polje.Vrsta == "Komunalija")
            {
                if (poljaIsteBoje[(poljaIsteBoje.IndexOf(polje) + 1) % 2].Vlasnik != polje.Vlasnik)
                {
                    polje.CenaRente = 4; //sa ovim mnozimo rezultat sa kockice
                }
                else
                {
                    polje.CenaRente = 10;
                }
            }
            else if (proslaPetlja && polje.CenaRente == polje.PrvaCenaRente)
            {
                foreach (Polje p in poljaIsteBoje)
                {
                    p.CenaRente *= 2;
                    setNekretnina.Add(p);
                    //duplo veca kad ima set polja
                }

            }

            return true;
        }
 
    }
}
