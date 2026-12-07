using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Monopol
{

    partial class frmIgra : Form
    {

        List<Igrac> igraci = new List<Igrac>();
        Point[] polja = new Point[40];
        int kocka1 = 1;
        int kocka2 = 1;
        int brojPromena = 0;
        Random rnd = new Random();
        int naPotezu = 0;
        int preostaliKoraci;
        int kolikoDuplih = 0;
        List<Polje> poljaTable = new List<Polje>();
        List<Kartica> sanse = new List<Kartica>();
        List<Kartica> drzavnablg = new List<Kartica>();
        Queue<Kartica> sanseZaIgru = new Queue<Kartica>();
        Queue<Kartica> drzavnaZaIgru = new Queue<Kartica>();
        bool presaoIDI = false;
        bool dodatnoBacanje = false;
        Dictionary<Color, List<Polje>> poljaPoBojama = new Dictionary<Color, List<Polje>>();

        public frmIgra(List<Igrac> igraci)
        {
            InitializeComponent();
            this.igraci = igraci;
        }
        #region Postavka
        private void frmIgra_Load(object sender, EventArgs e)
        {
            NapraviPolja();
            NapraviBlagajinu();
            NapraviSanse();
            pbxKocka1.Refresh();
            pbxKocka2.Refresh();


            //polja na donjoj strani, s desna na levo
            int x = 1;
            for (int i = 0; i < 10; i++)
            {
                polja[i].X = pbxTabla.Width - 59 * x;     //umesto 42 je 59 jer sam povecala tablu, bice i na svim ostalim mestima
                polja[i].Y = pbxTabla.Height - 42;        // umesto 30 je 42
                x++;
            }
            //polja na levoj strani, odozdo na gore
            x = 1;
            for (int i = 10; i < 20; i++)
            {
                polja[i].X = 42;
                polja[i].Y = pbxTabla.Height - 59 * x;
                x++;
            }
            //polja na gornjoj strani, s leva na desno
            x = 1;
            for (int i = 20; i < 30; i++)
            {
                polja[i].X = 59 * x;
                polja[i].Y = 42;
                x++;
            }
            //polja na desnoj strani, odozgo na dole
            x = 1;
            for (int i = 30; i < 40; i++)
            {
                polja[i].X = pbxTabla.Width - 42;
                polja[i].Y = 59 * x;
                x++;
            }
            foreach (Igrac i in igraci)
            {
                i.TrenutnoPolje = poljaTable[0];
                i.Pozicija = 0;
                PictureBox pbx = new PictureBox();
                pbx.Image = i.SlikaFigurice;
                pbx.SizeMode = PictureBoxSizeMode.Zoom;
                pbx.Size = new Size(40, 40);            //posto je povecana tabla povecane su i figurice
                pbx.BackColor = Color.Transparent;
                pbxTabla.Controls.Add(pbx);     // dete table => providnost radi preko slike
                i.Pbx = pbx;
                PostaviFiguricu(i);
            }
            PrikaziStanjeIgraca();
        }
        void NapraviPolja() //sta da radim sa vodovom i tim glupostima
        {
            poljaTable.Add(new Polje(0, "IDI", "Start", 200));
            poljaTable.Add(new Polje(1, "AVENIJA POPA\n JOCE", "Nekretnina", 60, Color.Brown));
            poljaTable.Add(new Polje(2, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0));
            poljaTable.Add(new Polje(3, "AVENIJA POPA \nMIŠKA", "Nekretnina", 60, Color.Brown));
            poljaTable.Add(new Polje(4, "POREZ NA PLATU", "Kazna", -150));
            poljaTable.Add(new Polje(5, "GLAVNA STANICAn 110", "Stanica", 200, Color.White));//stanice su bele
            poljaTable.Add(new Polje(6, "ULICA KNEZA MILOŠA", "Nekretnina", 100, Color.LightBlue));
            poljaTable.Add(new Polje(7, "ŠANSA", "Šansa", 0));
            poljaTable.Add(new Polje(8, "ŠIMANOVCI", "Nekretnina", 100, Color.LightBlue));
            poljaTable.Add(new Polje(9, "TRG ZVONKO \nBOGDANA", "Nekretnina", 120, Color.LightBlue));
            poljaTable.Add(new Polje(10, "POSETA ZATVORU/ZATVOR", "Zatvor", 0));
            poljaTable.Add(new Polje(11, "BLOK \nKETOVIĆ", "Nekretnina", 140, Color.HotPink));
            poljaTable.Add(new Polje(12, "STRUJA", "Komunalija", 150));
            poljaTable.Add(new Polje(13, "ANA \nANŽUJSKA", "Nekretnina", 140, Color.HotPink));
            poljaTable.Add(new Polje(14, "CARICE \nSOFIJE", "Nekretnina", 160, Color.HotPink));
            poljaTable.Add(new Polje(15, "STANICA 207", "Stanica", 200, Color.White));
            poljaTable.Add(new Polje(16, "KRALJA PETRA\n PRVOG", "Nekretnina", 180, Color.Orange));
            poljaTable.Add(new Polje(17, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0));
            poljaTable.Add(new Polje(18, "CRKVA SVETOG\n LUKE", "Nekretnina", 180, Color.Orange));
            poljaTable.Add(new Polje(19, "BULEVAR\n MLADIĆA", "Nekretnina", 200, Color.Orange));
            poljaTable.Add(new Polje(20, "BESPLATAN \nPARKING", "Parking", 180));
            poljaTable.Add(new Polje(21, "CRKVA SVETOG\n VASILIJA", "Nekretnina", 220, Color.Red));
            poljaTable.Add(new Polje(22, "ŠANSA", "Šansa", 0));
            poljaTable.Add(new Polje(23, "TRG ANDREJA \nVELIKOG", "Nekretnina", 220, Color.Red));
            poljaTable.Add(new Polje(24, "AVENIJA CARA \nPAVELA", "Nekretnina", 240, Color.Red));
            poljaTable.Add(new Polje(25, "STANICA 109", "Stanica", 200, Color.White));
            poljaTable.Add(new Polje(26, "ULICA DJORDJA\n VUKLJE", "Nekretnina", 260, Color.Yellow));
            poljaTable.Add(new Polje(27, "MOST JOVANA\n ANTOVIĆA", "Nekretnina", 260, Color.Yellow));
            poljaTable.Add(new Polje(28, "GRADSKI VODOVOD", "Komunalija", 150));//
            poljaTable.Add(new Polje(29, "BLOK IVANA", "Nekretnina", 280, Color.Yellow));
            poljaTable.Add(new Polje(30, "IDI U ZATVOR", "Zatvor", 0));
            poljaTable.Add(new Polje(31, "TOPOVI PUKOVNIKA\n MIHAJLA", "Nekretnina", 300, Color.Green));
            poljaTable.Add(new Polje(32, "TERENI SRETENA\n PETROVIĆA", "Nekretnina", 300, Color.Green));
            poljaTable.Add(new Polje(33, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0));
            poljaTable.Add(new Polje(34, "STADION LAZAR\n MAKSIMOVIĆA", "Nekretnina", 320, Color.Green));
            poljaTable.Add(new Polje(35, "STANICA 206", "Stanica", 200, Color.White));
            poljaTable.Add(new Polje(36, "ŠANSA", "Šansa", 0));
            poljaTable.Add(new Polje(37, "GALERIJA SAVIĆA", "Nekretnina", 350, Color.RoyalBlue));
            poljaTable.Add(new Polje(38, "DODATNI POREZ", "Kazna", -150));
            poljaTable.Add(new Polje(39, "BULEVAR\n KRALJICE MIONE", "Nekretnina", 400, Color.RoyalBlue));

            //stavljamo sve nekretnine u dictionary da posle mozemo da proverimo jel neko ima set polja
            foreach (Polje p in poljaTable)
            {
                if (p.Boja.IsEmpty) continue;

                if (!poljaPoBojama.ContainsKey(p.Boja)) poljaPoBojama[p.Boja] = new List<Polje>();
                poljaPoBojama[p.Boja].Add(p);
            }
        }
        Queue<Kartica> PomesajKarte(List<Kartica> x)
        {
            x = x.Shuffle().ToList(); //ne moze samo x.shuffle jer ta metoda vraca nesto slicno novoj listi tipa IEnumerable<Kartica> a ne radi nista nad listom x tkd mora ovako
            Queue<Kartica> q = new Queue<Kartica>();
            for (int i = 0; i < x.Count; i++)
            {
                q.Enqueue(x[i]);
            }
            return q;
        }
        void NapraviBlagajinu()
        {
            drzavnablg.Add(new Kartica("Idi do polja IDI (Uzmi 200)", "novopolje", 0));
            drzavnablg.Add(new Kartica("IZADJI BESPLATNO IZ ZATVORA. Mozes da cuvas ovu karticu dok ti ne zatreba.", "freeizzatvora", 0));
            drzavnablg.Add(new Kartica("IDI PRAVO U ZATVOR. Nemoj da prelazis polje IDI, nemoj da uzimas 200.", "zatvor", 10));
            drzavnablg.Add(new Kartica("Troskovi skolovanja. Plati 50.", "novac", -50));
            drzavnablg.Add(new Kartica("Treba da platis odrzavanje ulica: plati 40 za svaku kucu i 115 za svaki hotel koji posedujes.", "popravke", 40));
            drzavnablg.Add(new Kartica("Bolnički troškovi: plati 100.", "novac", -100));
            drzavnablg.Add(new Kartica("Troskovi lecenja: plati 50.", "novac", -50));
            drzavnablg.Add(new Kartica("Osvojio si drugu nagradu na izboru lepote. Uzmi 10.", "novac", 10));
            drzavnablg.Add(new Kartica("Doslo je do greske u banci u tvoju korist. Uzmi 200.", "novac", 200));
            drzavnablg.Add(new Kartica("Primio si 50 od prodaje akcija.", "novac", 50));
            drzavnablg.Add(new Kartica("Uzmi 25 kao naknadu za konsultacije.", "novac", 25));
            drzavnablg.Add(new Kartica("Danas ti je rođendan. Uzmi 10 od svakog igrača.", "uzmiteodsvih", 10));
            drzavnablg.Add(new Kartica("Nasledio si 100.", "novac", 100));
            drzavnablg.Add(new Kartica("Dobio si povraćaj poreza. Uzmi 20.", "novac", 20));
            drzavnablg.Add(new Kartica("Primili ste novac iz fonda za zivotno osiguranje. Uzmite 100.", "novac", 100));
            drzavnablg.Add(new Kartica("Primili ste novac iz fonda za odmor. Uzmite 100.", "novac", 100));
            drzavnaZaIgru = PomesajKarte(drzavnablg);
        }
        void NapraviSanse()
        {
            sanse.Add(new Kartica("Idi do najbližeg polja vodovod ili struja. Ako ga niko ne poseduje, možete da ga kupite od banke. Ako ga je neko vec kupio, baci kockice i plati vlasniku 10 puta veci iznos od rezultata koji ste dobili.", "najblizakomunalija", 0));
            sanse.Add(new Kartica("Idi do najbliže zeleznicke stanice. Ako je niko ne poseduje, možes da je kupis od banke. Ako je neko poseduje, plati vlasniku dvostruku vrednost iznosa koji je naznacen.", "najblizastanica", 0));
            sanse.Add(new Kartica("Idi do najbliže zeleznicke stanice. Ako je niko ne poseduje, možes da je kupis od banke. Ako je neko poseduje, plati vlasniku dvostruku vrednost iznosa koji je naznacen.", "najblizastanica", 0));
            sanse.Add(new Kartica("Idi do polja Avenija cara Pavela. Ako predjes polje IDI, uzmi 200.", "novopolje", 24));
            sanse.Add(new Kartica("Idi do polja IDI (Uzmi 200)", "novopolje", 0));
            sanse.Add(new Kartica("Idi do polja Blok Ketović. Ako predjes polje IDI, uzmi 200.", "novopolje", 11));
            sanse.Add(new Kartica("Nastavi napred do polja Bulevar kraljice Mione.", "novopolje", 39));
            sanse.Add(new Kartica("Idi do polja Glavna stanica 110. Ako predjes polje IDI, uzmi 200.", "novopolje", 5));
            sanse.Add(new Kartica("Idi tri polja unazad.", "pomeri", -3));
            sanse.Add(new Kartica("Dobio si kaznu za prekoracenje brzine. Plati 15.", "kazna", -15));
            sanse.Add(new Kartica("Izabran si za predsednika odbora. Plati svakom igraču 50.", "platisvima", 50));
            sanse.Add(new Kartica("Treba da izvrsis popravke na svim svojim objektima: za svaku kucu plati 25, za svaki hotel plati 100.", "popravke", 25));//mnozice se  sa 4, jer ne mogu da prosledim oba
            sanse.Add(new Kartica("IDI PRAVO U ZATVOR. Nemoj da prelazis polje IDI, nemoj da uzimas 200.", "zatvor", 10));
            sanse.Add(new Kartica("Banka ti placa dividendu od 50.", "novac", 50));
            sanse.Add(new Kartica("Vreme je da naplatis kiriju za svoju zgradu. Uzmi 150.", "novac", 150));
            sanse.Add(new Kartica("IZADJI BESPLATNO IZ ZATVORA. Mozes da cuvas ovu karticu dok ti ne zatreba.", "freeizzatvora", 0));
            sanseZaIgru = PomesajKarte(sanse);
        }
        #endregion

        #region Kockice
        #region Crtanje
        void NacrtajKocku(PictureBox pbx, int kocka, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int sirina = pbx.Width;
            int visina = pbx.Height;
            g.Clear(Color.White);
            g.DrawRectangle(new Pen(Color.Black, 5), 1, 1, sirina - 3, visina - 3);
            Point[] tacke =
                {
                    new Point(sirina / 4, visina / 4),//gore levo
                    new Point(sirina * 3 / 4, visina / 4),//gore desno
                    new Point(sirina / 4, visina / 2),//sredina levo
                    new Point(sirina / 2, visina / 2),//sredina
                    new Point(sirina * 3 / 4, visina / 2),//desno sredina
                    new Point(sirina / 4, visina * 3 / 4),//dole levo
                    new Point(sirina * 3 / 4, visina * 3 / 4)//dole desno
                };

            switch (kocka)
            {
                case 1: NacrtajTackicu(g, tacke[3]); break;
                case 2: NacrtajTackicu(g, tacke[0]); NacrtajTackicu(g, tacke[6]); break;
                case 3: NacrtajTackicu(g, tacke[3]); NacrtajTackicu(g, tacke[0]); NacrtajTackicu(g, tacke[6]); break;
                case 4: NacrtajTackicu(g, tacke[0]); NacrtajTackicu(g, tacke[1]); NacrtajTackicu(g, tacke[5]); NacrtajTackicu(g, tacke[6]); break;
                case 5: NacrtajTackicu(g, tacke[0]); NacrtajTackicu(g, tacke[1]); NacrtajTackicu(g, tacke[5]); NacrtajTackicu(g, tacke[6]); NacrtajTackicu(g, tacke[3]); break;
                case 6:
                    for (int i = 0; i < tacke.Length; i++)
                    {
                        if (i == 3) continue;
                        NacrtajTackicu(g, tacke[i]);
                    }
                    break;
            }
        }
        void NacrtajTackicu(Graphics g, Point tacka)
        {
            g.FillEllipse(Brushes.Black,
                tacka.X - 5,
                tacka.Y - 5,
                10, 10);
        }
        private void pbxKocka1_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKocku(pbxKocka1, kocka1, e);
        }

        private void pbxKocka2_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKocku(pbxKocka2, kocka2, e);
        }
        #endregion

        #region Bacanje
        private void btnKocke_Click(object sender, EventArgs e)
        {
            Igrac igrac = igraci[naPotezu];
            if (igrac.UZatvoru)
            {
                //treb dodati
            }
            btnKocke.Enabled = false;
            brojPromena = 0;
            tmrKocka.Start();
            //KrajPoteza();da ne bi nestalo odmah, a menjace se igrac tek kad baci kockicu(pise ko baca kockicu)
        }
        private void tmrKocka_Tick(object sender, EventArgs e)
        {
            kocka1 = rnd.Next(1, 7);
            kocka2 = rnd.Next(1, 7);
            pbxKocka1.Invalidate();
            pbxKocka2.Invalidate();
            brojPromena++;
            if (brojPromena >= 15)
            {
                tmrKocka.Stop();
                //btnKocke.Enabled = true;
                ProveriBacanje();
            }
        }
        void ProveriBacanje()
        {
            Igrac igrac = igraci[naPotezu];
            if (!igrac.UZatvoru)
            {
                if (kocka1 == kocka2)
                {
                    kolikoDuplih++;
                    if (kolikoDuplih == 3)
                    {
                        MessageBox.Show("Tri puta ste bacili duple! Idete u zatvor.", "Zatvor");
                        PosaljiUZatvor(igrac);
                        kolikoDuplih = 0;
                        dodatnoBacanje = false;
                        KrajPoteza();
                        return;
                    }
                    dodatnoBacanje = true;
                }
                else
                {
                    kolikoDuplih = 0;
                    dodatnoBacanje = false;
                }
                PomeriIgraca(kocka1 + kocka2);
                return;
            }

            if (kocka1 == kocka2)
            {
                MessageBox.Show("Bacili ste dupli broj, izlazite iz zatvora!", "Zatvor");
                IzadjiIzZatvora(igrac);
                return;
            }
            igraci[naPotezu].KrugUZatvoru++;
            if (igraci[naPotezu].KrugUZatvoru == 3)
            {
                MessageBox.Show("Treći put bez duplog broja. Plaćate 50 i izlazite.", "Zatvor");
                igrac.Novac -= 50;
                IzadjiIzZatvora(igrac);
                return;
            }
            MessageBox.Show("Niste bacili dupli broj, ostajete u zatvoru.", "Zatvor");
            KrajPoteza();
        }
        #endregion
        #endregion

        #region Kretanje

        private void tmrKretanje_Tick(object sender, EventArgs e)//
        {
            Igrac igrac = igraci[naPotezu];
            igrac.Pozicija = (igrac.Pozicija + 1) % 40;
            igraci[naPotezu].TrenutnoPolje = poljaTable[igrac.Pozicija];
            if (igrac.Pozicija == 0) presaoIDI = true;
            PostaviFiguricu(igrac);
            preostaliKoraci--;

            if (preostaliKoraci == 0) //mozda ovde ona provera bacanja? nz stv sta se desava gde
            {
                /* if (igraci[naPotezu].TrenutnoPolje.Naziv == "IDI U ZATVOR")
                 {
                     igraci[naPotezu].TrenutnoPolje = poljaTable[10];//zatvor
                     igraci[naPotezu].Pozicija = 10;
                     PostaviFiguricu(igraci[naPotezu]);
                     igraci[naPotezu].UZatvoru = true;
                     kocka1 = kocka1 + kocka2;//da ne bi bile iste da bi presao na sledeceg igraca
                ili samo PosaljiUZatvor(igraci[naPotezu]);
                } */
                tmrKretanje.Stop();
                ProveraPolja();//ovde je umesto krajPoteza() sada provera polja
                if (igrac.UZatvoru)
                {
                    dodatnoBacanje = false;
                    KrajPoteza();
                }
                else if (dodatnoBacanje)
                {
                    //kolikoDuplih++;
                    btnKocke.Enabled = true;
                    dodatnoBacanje = false;
                }
                else
                {
                    kolikoDuplih = 0;
                    dodatnoBacanje = false;
                    KrajPoteza();
                }
                PrikaziStanjeIgraca();
            }
        }
        void NovoPolje(Igrac igrac, int polje)
        {
            if (polje < igrac.Pozicija && !igrac.UZatvoru) presaoIDI = true;
            igrac.Pozicija = polje;
            igrac.TrenutnoPolje = poljaTable[polje];
            PostaviFiguricu(igrac);
            ProveraPolja();
        }
        void PostaviFiguricu(Igrac igrac)
        {
            Point p = polja[igrac.Pozicija];
            int pomeraj = (igrac.Index - 1) * 6;   // da se figurice na istom polju ne poklope <- ne radi
            igrac.Pbx.Location = new Point(p.X - 15 + pomeraj, p.Y - 15 + pomeraj);//ya sada neka bude zakomentarisano dok ne smislimo nesto pamento
        }
        void PomeriIgraca(int koraka)
        {
            preostaliKoraci = koraka;
            tmrKretanje.Start();
        }

        #endregion

        #region Provere poteza
        void ProveraPolja() //razdvojila sam metodu KrajPoteza zbog onog gore, da ne nestane odmah sve kad se pomeri figurica nego tek kad krene sledeci igrac
        {
            Igrac igrac = igraci[naPotezu];
            Polje polje = igrac.TrenutnoPolje;
            if (presaoIDI)
            {
                igrac.Novac += 200;
                MessageBox.Show("Presli ste polje IDI, dobijate 200 :)", "Dobili ste novac!");
                presaoIDI = false;
            }
            if (polje.Indeks == 30)            // IDI U ZATVOR
            {
                PosaljiUZatvor(igrac);
                return;
            }
            switch (polje.Vrsta)
            {
                case "Nekretnina":
                case "Stanica":
                    if (polje.Vlasnik == null)
                    {
                        DialogResult r = MessageBox.Show(
                            $"Želite li da kupite {polje.Naziv} za {polje.Cena}?",
                            "KUPOVINA",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (r == DialogResult.Yes && !igrac.KupiPolje(polje, poljaPoBojama[polje.Boja]))
                            MessageBox.Show("Nemate dovoljno novca!");
                    }
                    else if (polje.Vlasnik != igrac)
                    {
                        polje.Naplati(igrac);
                    }
                    break;
                case "Kazna":
                    igrac.Novac += polje.Cena;       // Cena je već negativna (-150)
                    MessageBox.Show("Stali ste na polje za porez! Placate 150!", "Porez");
                    break;
                case "Šansa":
                    IzvuciKarticu(igrac, sanseZaIgru, "Šansa");
                    break;
                case "Državna Blagajna":
                    IzvuciKarticu(igrac, drzavnaZaIgru, "Državna blagajna");
                    break;
            }
        }
        void KrajPoteza() //na drugom mestu se sad proverava da li ima duple i koliko (dodatnoBacanje)
        {
            naPotezu = (naPotezu + 1) % igraci.Count;
            kolikoDuplih = 0;
            btnKocke.Enabled = true;
            dodatnoBacanje = false;
            PrikaziStanjeIgraca();
        }

        #endregion

        #region Zatvor
        void PosaljiUZatvor(Igrac igrac)
        {
            MessageBox.Show("U zatvoru ste :(", "Zatvor");
            igrac.UZatvoru = true;
            NovoPolje(igrac, 10);
        }
        void IzadjiIzZatvora(Igrac igrac)
        {
            igrac.UZatvoru = false;
            igrac.KrugUZatvoru = 0;
            dodatnoBacanje = false;
            PomeriIgraca(kocka1 + kocka2);
        }
        #endregion

        #region Kartice
        void IzvuciKarticu(Igrac igrac, Queue<Kartica> x, string naslov)
        {
            Kartica karta = x.Dequeue();
            MessageBox.Show(karta.Tekst, naslov);
            if (karta.Tip == "freeizzatvora")
            {
                igrac.Kartice.Add(karta);
                return;
            }
            PrimeniKartu(karta, igrac);
            x.Enqueue(karta); //vracaju se u krug kartice
        }
        void PrimeniKartu(Kartica karta, Igrac igrac)
        {
            switch (karta.Tip)
            {
                case "novac":
                    igrac.Novac += karta.Vrednost;
                    break;
                case "kazna":
                    igrac.Novac += karta.Vrednost;
                    break;
                case "novopolje":
                    NovoPolje(igrac, karta.Vrednost);
                    break;
                case "pomeri": //ne koristi se novo polje da ne bi reklo da si presao IDI kad je indeks prvog polja veci od drugog
                    igrac.Pozicija = (igrac.Pozicija + karta.Vrednost + 40) % 40;
                    igrac.TrenutnoPolje = poljaTable[igrac.Pozicija];
                    PostaviFiguricu(igrac);
                    ProveraPolja();
                    break;
                case "zatvor":
                    PosaljiUZatvor(igrac);
                    break;
                case "najblizastanica":
                    NovoPolje(igrac, NajbliziNapred(igrac.Pozicija, "stanica"));
                    break;
                case "najblizakomunalija":
                    NovoPolje(igrac, NajbliziNapred(igrac.Pozicija, "komunalija"));
                    break;
                case "platisvima":
                    foreach (Igrac drugi in igraci)
                    {
                        if (drugi != igrac)
                        {
                            drugi.Novac += karta.Vrednost;
                            igrac.Novac -= karta.Vrednost;
                        }
                    }
                    break;
                case "uzmiteodsvih":
                    foreach (Igrac drugi in igraci)
                    {
                        if (drugi != igrac)
                        {
                            drugi.Novac -= karta.Vrednost;
                            igrac.Novac += karta.Vrednost;
                        }
                    }
                    break;
                case "popravke":
                    if (igrac.Pozicija == 2 || igrac.Pozicija == 17 || igrac.Pozicija == 33) //drzavna blagajna
                    {
                        igrac.Novac -= igrac.UkupanBrojKuca * 40;
                        igrac.Novac -= igrac.UkupanBrojHotela * 115;
                    }
                    else //sansa
                    {
                        igrac.Novac -= igrac.UkupanBrojKuca * 25;
                        igrac.Novac -= igrac.UkupanBrojHotela * 100;
                    }
                    break;
            }
        }
        int NajbliziNapred(int pozicija, string tip)
        {
            // sansa i drzavna blagajna su na poljima 2,7,17,22,33,36 tkd samo ta polja proveravam
            if (tip == "komunalija")
            {
                switch (pozicija)
                {
                    case 2:
                    case 7:
                    case 33:
                    case 36:
                        return 12;//struja
                    case 17:
                    case 22:
                        return 28;//vodovod
                }
            }
            else if (tip == "stanica")
            {
                switch (pozicija)
                {
                    case 2:
                    case 36:
                        return 5;//glavna 110
                    case 7:
                        return 15;//207
                    case 17:
                    case 22:
                        return 25;//109
                    case 33:
                        return 35;//216
                }
            }
            return 0;

        }
        #endregion

        void PrikaziStanjeIgraca()//msm da ovde nesto ne radi lepo kad se prikazuju imena
        {
            lblIspisPoteza.Text = $"Na potezu je: {igraci[naPotezu].Ime}";
            lblIspisNovca.Text = $"Trenutno stanje novca: {igraci[naPotezu].Novac}";
            if (kocka1 == kocka2) lblSledeciIgrac.Text = $"Kockicu baca {igraci[naPotezu].Ime}";
            else lblSledeciIgrac.Text = $"Kockicu baca {igraci[(naPotezu + 1) % igraci.Count].Ime}";
            pnlNekretnine.Refresh();
        }

        private void pbxTabla_Click(object sender, EventArgs e)
        {

        }

        private void pnlNekretnine_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int sirina = 80, visina = 110, razmak = 39;
            int kolone = (pnlNekretnine.Width + razmak) / (sirina + razmak);

            for (int i = 0; i < igraci[naPotezu].Nekretnine.Count; i++)
            {
                int x = (i % kolone) * (sirina + razmak);
                int y = (i / kolone) * (visina + razmak);
                Polje kartica = igraci[naPotezu].Nekretnine[i];

                NacrtajKarticu(g, x, y, kartica);   // tvoja metoda
            }
        }
        public void NacrtajKarticu(Graphics g, int x, int y, Polje kartica)
        {
             Brush cetka = new SolidBrush(Color.White);
            g.FillRectangle(cetka, x, y, 120, 160);
           //zbog renti proveritit visinu 
           
           cetka = new SolidBrush(kartica.Boja);

            Pen olovka = new Pen(Color.Black, 2);
            g.DrawRectangle(olovka, x, y, 120, 160);
            Font font = new Font("Segoe UI", 9);
            g.FillRectangle(cetka, x, y, 120, 50);
            g.DrawString(kartica.Naziv, font, Brushes.Black, x +5, y + 8);
                 
      ;
        }
    }
}