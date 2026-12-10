using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Monopol
{

    partial class frmIgra : Form
    {
        List<Igrac> igraci = new List<Igrac>();
        PointF[] polja = new PointF[40]; //PointF da bi moglo lepo da se skalira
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
        int visinaEkrana;
        int sirinaEkrana;
        bool cekaOdlukuZatvora = false;
        bool placaRentuKomunalije = false;
        PictureBox[] pbxKucice;
        int parking = 0;
        SoundPlayer muzika = new SoundPlayer(Properties.Resources.husshusshuss);

        public frmIgra(List<Igrac> igraci)
        {
            InitializeComponent();
            this.igraci = igraci;
        }

        #region Postavka
        private void frmIgra_Load(object sender, EventArgs e)
        {
            NapraviPolja();
            //izbrisi ovo posle, samo je za testiranje
            igraci[0].KupiPolje(poljaTable[1], poljaPoBojama[Color.Brown]);
            igraci[0].KupiPolje(poljaTable[3], poljaPoBojama[Color.Brown]);

            NapraviBlagajinu();
            NapraviSanse();
            pbxKocka1.Refresh();
            pbxKocka2.Refresh();
            float staraSirina = pbxTabla.Width;
            float staraVisina = pbxTabla.Height;
            visinaEkrana = this.ClientSize.Height; //da bi bilo proporcionalno u odnosu na ekran
            sirinaEkrana = this.ClientSize.Width;
            pbxTabla.Height = visinaEkrana - 10;
            pbxTabla.Width = pbxTabla.Height;
            DodajPbxZaKucice(); 
            float skalaX = pbxTabla.Width / staraSirina;
            float skalaY = pbxTabla.Height / staraVisina;
            pbxKucice = [ pbxZvonko, pbxSimanovci, pbxMilos, pbxPopMihailo, pbxPopJoca,
                pbxKetovic, pbxAna, pbxSofija, pbxPetarI, pbxLuka, pbxMladic, pbxMihailo, pbxSreten,
                pbxLazar, pbxSavic, pbxMiona, pbxVasilije, pbxAndrej, pbxPavel, pbxDjordje, pbxAntovic,
                pbxIvan ];

            foreach (PictureBox pbx in pbxKucice) //skalira poziciju i velicinu
            {
                pbx.Location = new Point(pbx.Left - pbxTabla.Left, pbx.Top - pbxTabla.Top);
                pbx.Parent = pbxTabla;
                pbx.Left = (int)Math.Round(pbx.Left * skalaX);
                pbx.Top = (int)Math.Round(pbx.Top * skalaY);
                pbx.Width = (int)Math.Round(pbx.Width * skalaX);
                pbx.Height = (int)Math.Round(pbx.Height * skalaY);
                pbx.BackColor = Color.Transparent;
            }

            //polja na donjoj strani, s desna na levo
            int x = 1;
            for (int i = 0; i < 10; i++)
            {
                polja[i].X = pbxTabla.Width - 41 * x * visinaEkrana / (float)500; //skalirano u odnosu na ekran, 42 i 30 su kada je ekran 500x500
                polja[i].Y = pbxTabla.Height - 30 * visinaEkrana / (float)500;
                x++;
            }
            //polja na levoj strani, odozdo na gore
            x = 1;
            for (int i = 10; i < 20; i++)
            {
                polja[i].X = 30 * visinaEkrana / (float)500;
                polja[i].Y = pbxTabla.Height - 41 * x * visinaEkrana / (float)500;
                x++;
            }
            //polja na gornjoj strani, s leva na desno
            x = 1;
            for (int i = 20; i < 30; i++)
            {
                polja[i].X = 41 * x * visinaEkrana / (float)500;
                polja[i].Y = 30 * visinaEkrana / (float)500;
                x++;
            }
            //polja na desnoj strani, odozgo na dole
            x = 1;
            for (int i = 30; i < 40; i++)
            {
                polja[i].X = pbxTabla.Width - 30 * visinaEkrana / (float)500;
                polja[i].Y = 41 * x * visinaEkrana / (float)500;
                x++;
            }
            foreach (Igrac i in igraci)
            {
                i.TrenutnoPolje = poljaTable[0];
                i.Pozicija = 0;
                PictureBox pbx = new PictureBox();
                pbx.Image = i.SlikaFigurice;
                pbx.SizeMode = PictureBoxSizeMode.Zoom;
                pbx.Size = new Size((int)(30 * visinaEkrana / (float)500),
                    (int)(30 * visinaEkrana / (float)500));    //posto je povecana tabla povecane su i figurice
                pbx.BackColor = Color.Transparent;
                pbxTabla.Controls.Add(pbx);     // dete table => providnost radi preko slike
                i.Pbx = pbx;
                PostaviFiguricu(i);
            }
            PrikaziStanjeIgraca();

        }
        void NapraviPolja()
        {
            poljaTable.Add(new Polje(0, "IDI", "Start", 200, new int[1]));//cena rente ovakvih polja je 0
            poljaTable.Add(new Polje(1, "AVENIJA POPA\n JOCE", "Nekretnina", 60, new int[] { 2, 10, 30, 90, 160, 250 }, Color.Brown));
            poljaTable.Add(new Polje(2, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0, new int[1]));
            poljaTable.Add(new Polje(3, "AVENIJA POPA \nMIŠKA", "Nekretnina", 60, new int[] { 4, 20, 60, 180, 320, 450 }, Color.Brown));
            poljaTable.Add(new Polje(4, "POREZ NA PLATU", "Kazna", -150, new int[] { 0 }));
            poljaTable.Add(new Polje(5, "GLAVNA STANICA\n 110", "Stanica", 200, new int[] { 25 }, Color.LightGray));//stanice su svetlosive
            poljaTable.Add(new Polje(6, "ULICA KNEZA MILOŠA", "Nekretnina", 100, new int[] { 6, 30, 90, 270, 400, 550 }, Color.LightBlue));
            poljaTable.Add(new Polje(7, "ŠANSA", "Šansa", 0, new int[1]));
            poljaTable.Add(new Polje(8, "ŠIMANOVCI", "Nekretnina", 100, new int[] { 6, 30, 90, 270, 400, 550 }, Color.LightBlue));
            poljaTable.Add(new Polje(9, "TRG ZVONKO \nBOGDANA", "Nekretnina", 120, new int[] { 8, 40, 100, 300, 450, 600 }, Color.LightBlue));
            poljaTable.Add(new Polje(10, "POSETA ZATVORU/ZATVOR", "Zatvor", 0, new int[1]));
            poljaTable.Add(new Polje(11, "BLOK \nKETOVIĆ", "Nekretnina", 140, new int[] { 10, 50, 150, 450, 625, 750 }, Color.HotPink));
            poljaTable.Add(new Polje(12, "STRUJA", "Komunalija", 150, new int[] { -1 }, Color.White));//cena ce biti -1 za ovo da bi prepoznali da treba da se bacaju kockice
            poljaTable.Add(new Polje(13, "ANA \nANŽUJSKA", "Nekretnina", 140, new int[] { 10, 50, 150, 450, 625, 750 }, Color.HotPink));
            poljaTable.Add(new Polje(14, "CARICE \nSOFIJE", "Nekretnina", 160, new int[] { 12, 60, 180, 500, 700, 900 }, Color.HotPink));
            poljaTable.Add(new Polje(15, "STANICA 207", "Stanica", 200, new int[] { 25 }, Color.LightGray));
            poljaTable.Add(new Polje(16, "KRALJA PETRA\n PRVOG", "Nekretnina", 180, new int[] { 14, 70, 200, 550, 750, 950 }, Color.Orange));
            poljaTable.Add(new Polje(17, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0, new int[1]));
            poljaTable.Add(new Polje(18, "CRKVA SVETOG\n LUKE", "Nekretnina", 180, new int[] { 14, 70, 200, 550, 750, 950 }, Color.Orange));
            poljaTable.Add(new Polje(19, "BULEVAR\n MLADIĆA", "Nekretnina", 200, new int[] { 16, 80, 220, 600, 800, 1000 }, Color.Orange));
            poljaTable.Add(new Polje(20, "BESPLATAN \nPARKING", "Parking", 0, new int[1]));
            poljaTable.Add(new Polje(21, "CRKVA SVETOG\n VASILIJA", "Nekretnina", 220, new int[] { 18, 90, 250, 700, 875, 1050 }, Color.Red));
            poljaTable.Add(new Polje(22, "ŠANSA", "Šansa", 0, new int[1]));
            poljaTable.Add(new Polje(23, "TRG ANDREJA \nVELIKOG", "Nekretnina", 220, new int[] { 18, 90, 250, 700, 875, 1050 }, Color.Red));
            poljaTable.Add(new Polje(24, "AVENIJA CARA \nPAVELA", "Nekretnina", 240, new int[] { 20, 100, 300, 750, 925, 1100 }, Color.Red));
            poljaTable.Add(new Polje(25, "STANICA 109", "Stanica", 200, new int[] { 25 }, Color.LightGray));
            poljaTable.Add(new Polje(26, "ULICA DJORDJA\n VUKLJE", "Nekretnina", 260, new int[] { 22, 110, 330, 800, 975, 1150 }, Color.Yellow));
            poljaTable.Add(new Polje(27, "MOST JOVANA\n ANTOVIĆA", "Nekretnina", 260, new int[] { 22, 110, 330, 800, 975, 1150 }, Color.Yellow));
            poljaTable.Add(new Polje(28, "GRADSKI VODOVOD", "Komunalija", 150, new int[] { -1 }, Color.White));//
            poljaTable.Add(new Polje(29, "BLOK IVANA", "Nekretnina", 280, new int[] { 24, 120, 360, 850, 1025, 1200 }, Color.Yellow));
            poljaTable.Add(new Polje(30, "IDI U ZATVOR", "Zatvor", 0, new int[1]));
            poljaTable.Add(new Polje(31, "TOPOVI PUKOVNIKA\n MIHAJLA", "Nekretnina", 300, new int[] { 26, 130, 390, 900, 1100, 1275 }, Color.Green));
            poljaTable.Add(new Polje(32, "TERENI SRETENA\n PETROVIĆA", "Nekretnina", 300, new int[] { 26, 130, 390, 900, 1100, 1275 }, Color.Green));
            poljaTable.Add(new Polje(33, "DRŽAVNA BLAGAJNA", "Državna Blagajna", 0, new int[1]));
            poljaTable.Add(new Polje(34, "STADION LAZAR\n MAKSIMOVIĆA", "Nekretnina", 320, new int[] { 28, 150, 450, 1000, 1200, 1400 }, Color.Green));
            poljaTable.Add(new Polje(35, "STANICA 206", "Stanica", 200, new int[] { 25 }, Color.LightGray));
            poljaTable.Add(new Polje(36, "ŠANSA", "Šansa", 0, new int[1]));
            poljaTable.Add(new Polje(37, "GALERIJA SAVIĆA", "Nekretnina", 350, new int[] { 35, 175, 500, 1100, 1300, 1500 }, Color.RoyalBlue));
            poljaTable.Add(new Polje(38, "DODATNI POREZ", "Kazna", -150, new int[1]));
            poljaTable.Add(new Polje(39, "BULEVAR\n KRALJICE MIONE", "Nekretnina", 400, new int[] { 50, 200, 600, 1400, 1700, 2000 }, Color.RoyalBlue));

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
            drzavnablg.Add(new Kartica("IZADJI BESPLATNO IZ ZATVORA. Možes da čuvas ovu karticu dok ti ne zatreba.", "freeizzatvora", 0));
            drzavnablg.Add(new Kartica("IDI PRAVO U ZATVOR. Nemoj da prelaziš polje IDI, nemoj da uzimaš 200.", "zatvor", 10));
            drzavnablg.Add(new Kartica("Troškovi školovanja. Plati 50.", "novac", -50));
            drzavnablg.Add(new Kartica("Treba da platiš održavanje ulica: plati 40 za svaku kuću i 115 za svaki hotel koji poseduješ.", "popravke", 40));
            drzavnablg.Add(new Kartica("Bolnički troškovi: plati 100.", "novac", -100));
            drzavnablg.Add(new Kartica("Troškovi lečenja: plati 50.", "novac", -50));
            drzavnablg.Add(new Kartica("Osvojio si drugu nagradu na izboru lepote. Uzmi 10.", "novac", 10));
            drzavnablg.Add(new Kartica("Došlo je do greške u banci u tvoju korist. Uzmi 200.", "novac", 200));
            drzavnablg.Add(new Kartica("Primio si 50 od prodaje akcija.", "novac", 50));
            drzavnablg.Add(new Kartica("Uzmi 25 kao naknadu za konsultacije.", "novac", 25));
            drzavnablg.Add(new Kartica("Danas ti je rođendan. Uzmi 10 od svakog igrača.", "uzmiteodsvih", 10));
            drzavnablg.Add(new Kartica("Nasledio si 100.", "novac", 100));
            drzavnablg.Add(new Kartica("Dobio si povraćaj poreza. Uzmi 20.", "novac", 20));
            drzavnablg.Add(new Kartica("Primili ste novac iz fonda za životno osiguranje. Uzmite 100.", "novac", 100));
            drzavnablg.Add(new Kartica("Primili ste novac iz fonda za odmor. Uzmite 100.", "novac", 100));
            drzavnaZaIgru = PomesajKarte(drzavnablg);
        }
        void NapraviSanse()
        {
            sanse.Add(new Kartica("Idi do najbližeg polja vodovod ili struja.", "najblizakomunalija", 0));
            sanse.Add(new Kartica("Idi do najbliže železnicke stanice.", "najblizastanica", 0));
            sanse.Add(new Kartica("Idi do najbliže železnicke stanice.", "najblizastanica", 0));
            sanse.Add(new Kartica("Idi do polja Avenija cara Pavela. Ako predješ polje IDI, uzmi 200.", "novopolje", 24));
            sanse.Add(new Kartica("Idi do polja IDI (Uzmi 200)", "novopolje", 0));
            sanse.Add(new Kartica("Idi do polja Blok Ketović. Ako predješ polje IDI, uzmi 200.", "novopolje", 11));
            sanse.Add(new Kartica("Nastavi napred do polja Bulevar kraljice Mione.", "novopolje", 39));
            sanse.Add(new Kartica("Idi do polja Glavna stanica 110. Ako predješ polje IDI, uzmi 200.", "novopolje", 5));
            sanse.Add(new Kartica("Idi tri polja unazad.", "pomeri", -3));
            sanse.Add(new Kartica("Dobio si kaznu za prekoračenje brzine. Plati 15.", "kazna", -15));
            sanse.Add(new Kartica("Izabran si za predsednika odbora. Plati svakom igraču 50.", "platisvima", 50));
            sanse.Add(new Kartica("Treba da izvršiš popravke na svim svojim objektima: za svaku kuću plati 25, za svaki hotel plati 100.", "popravke", 25));//mnozice se  sa 4, jer ne mogu da prosledim oba
            sanse.Add(new Kartica("IDI PRAVO U ZATVOR. Nemoj da prelaziš polje IDI, nemoj da uzimaš 200.", "zatvor", 10));
            sanse.Add(new Kartica("Banka ti plaća dividendu od 50.", "novac", 50));
            sanse.Add(new Kartica("Vreme je da naplatiš kiriju za svoju zgradu. Uzmi 150.", "novac", 150));
            sanse.Add(new Kartica("IZADJI BESPLATNO IZ ZATVORA. Možeš da čuvaš ovu karticu dok ti ne zatreba.", "freeizzatvora", 0));
            sanseZaIgru = PomesajKarte(sanse);
        }
        void DodajPbxZaKucice() //da bi bile transparentne u odnosu na tablu
        {
            pbxTabla.Controls.Add(pbxPopJoca);
            pbxTabla.Controls.Add(pbxPopMihailo);
            pbxTabla.Controls.Add(pbxMilos);
            pbxTabla.Controls.Add(pbxSimanovci);
            pbxTabla.Controls.Add(pbxZvonko);
            pbxTabla.Controls.Add(pbxKetovic);
            pbxTabla.Controls.Add(pbxAna);
            pbxTabla.Controls.Add(pbxSofija);
            pbxTabla.Controls.Add(pbxPetarI);
            pbxTabla.Controls.Add(pbxLuka);
            pbxTabla.Controls.Add(pbxMladic);
            pbxTabla.Controls.Add(pbxVasilije);
            pbxTabla.Controls.Add(pbxAndrej);
            pbxTabla.Controls.Add(pbxPavel);
            pbxTabla.Controls.Add(pbxDjordje);
            pbxTabla.Controls.Add(pbxAntovic);
            pbxTabla.Controls.Add(pbxIvan);
            pbxTabla.Controls.Add(pbxMihailo);
            pbxTabla.Controls.Add(pbxSreten);
            pbxTabla.Controls.Add(pbxLazar);
            pbxTabla.Controls.Add(pbxSavic);
            pbxTabla.Controls.Add(pbxMiona);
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
            if (cekaOdlukuZatvora) //da bi presao na sledeci potez ako nije kliknuo nijedno dugme
            {
                cekaOdlukuZatvora = false;
                btnIskoristiKarticu.Visible = false;
                btnPlati50.Visible = false;
                KrajPoteza();
            }
            btnKocke.Enabled = false;
            brojPromena = 0;
            tmrKocka.Start();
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
                ProveriBacanje();
            }
        }
        void ProveriBacanje()
        {
            Igrac igrac = igraci[naPotezu];
            if (placaRentuKomunalije)
            {
                placaRentuKomunalije = false;
                int cena = (kocka1 + kocka2) * igraci[naPotezu].TrenutnoPolje.CenaRente;
                igraci[naPotezu].TrenutnoPolje.Vlasnik.Novac += cena;
                igraci[naPotezu].Novac -= cena;
                MessageBox.Show($"Platili ste {cena} igraču {igraci[naPotezu].TrenutnoPolje.Vlasnik.Ime}.");
                return;
            }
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
            btnIskoristiKarticu.Visible = true;
            btnPlati50.Visible = true;
            cekaOdlukuZatvora = true;
            btnKocke.Enabled = true;
        }
        #endregion
        #endregion

        #region Kretanje

        private void tmrKretanje_Tick(object sender, EventArgs e)
        {
            Igrac igrac = igraci[naPotezu];
            igrac.Pozicija = (igrac.Pozicija + 1) % 40;
            igraci[naPotezu].TrenutnoPolje = poljaTable[igrac.Pozicija];
            if (igrac.Pozicija == 0) presaoIDI = true;
            PostaviFiguricu(igrac);
            preostaliKoraci--;

            if (preostaliKoraci == 0)
            {
                tmrKretanje.Stop();
                muzika.Stop();
                ProveraPolja();
                if (placaRentuKomunalije) return; //ako placa rentu ne krece se
                if (igrac.UZatvoru || igrac.NemaPara)//i ako je bankrotirao
                {
                    dodatnoBacanje = false;
                    KrajPoteza();
                }
                else if (dodatnoBacanje)
                {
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
            PointF p = polja[igrac.Pozicija];
            int pomeraj = (igrac.Index - 1) * 6;   // da se figurice na istom polju ne poklope <- ne radi
            igrac.Pbx.Location = new Point((int)p.X - 15 + pomeraj, (int)p.Y - 15 + pomeraj);
        }
        void PomeriIgraca(int koraka)
        {
            preostaliKoraci = koraka;
            muzika.PlayLooping();
            tmrKretanje.Start();
        }

        #endregion

        #region Provere poteza
        void ProveraPolja()
        {
            Igrac igrac = igraci[naPotezu];
            Polje polje = igrac.TrenutnoPolje;
            if (presaoIDI)
            {
                igrac.Novac += 200;
                MessageBox.Show("Prešli ste polje IDI, dobijate 200 :)", "Dobili ste novac!");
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
                            MessageBox.Show("Niste imali dovoljno novca!", "KUPOVINA",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (polje.Vlasnik != igrac)
                    {
                        polje.Naplati(igrac);
                        MessageBox.Show($"Stali ste na polje igraca {polje.Vlasnik.Ime}! Plaćate im {polje.CenaRente}.",
                            "Renta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                case "Komunalija":
                    if (polje.Vlasnik == null)
                    {
                        DialogResult r = MessageBox.Show(
                            $"Želite li da kupite {polje.Naziv} za {polje.Cena}?",
                            "KUPOVINA",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (r == DialogResult.Yes && !igrac.KupiPolje(polje, poljaPoBojama[polje.Boja]))
                            MessageBox.Show("Niste imali dovoljno novca!", "KUPOVINA",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (polje.Vlasnik != igrac)
                    {
                        placaRentuKomunalije = true;
                        MessageBox.Show($"Stali ste na polje igraca {polje.Vlasnik.Ime}! Bacate kockice i plaćate im {polje.CenaRente} puta veću vrednost.",
                            "Renta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnKocke_Click(null, null);
                        btnKocke.Enabled = true;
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
                case "Parking":
                    if (parking > 0)
                    {
                        igrac.Novac += parking;
                        MessageBox.Show("Besplatan parking! Dobijate nesto novca", "Parking");
                        parking = 0;
                    }
                    else
                    {
                        MessageBox.Show("Besplatan parking! Kasa je prazna.", "Parking");
                    }
                    break;
            }
            ProveriBankrot();
        }
        void KrajPoteza()
        {
            Igrac potencijalniPobednik = Pobednik();
            if (potencijalniPobednik != null)
            {
                KrajIgre(potencijalniPobednik);
                return;
            }
            naPotezu = (naPotezu + 1) % igraci.Count;
            while (igraci[naPotezu].NemaPara)
            {
                naPotezu = (naPotezu + 1) % igraci.Count;
            }
            kolikoDuplih = 0;
            btnKocke.Enabled = true;
            dodatnoBacanje = false;
            lbxNekretnine.Items.Clear();
            foreach (Polje p in igraci[naPotezu].SetNekretnina) lbxNekretnine.Items.Add(p.Naziv);
            PrikaziStanjeIgraca();
        }

        #endregion

        #region Zatvor
        void PosaljiUZatvor(Igrac igrac)
        {
            MessageBox.Show("U zatvoru ste :(", "Zatvor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            igrac.UZatvoru = true;
            NovoPolje(igrac, 10);
        }
        void IzadjiIzZatvora(Igrac igrac)
        {
            igrac.UZatvoru = false;
            igrac.KrugUZatvoru = 0;
            dodatnoBacanje = false;
            btnPlati50.Visible = false;
            btnIskoristiKarticu.Visible = false;
            cekaOdlukuZatvora = false;
            PomeriIgraca(kocka1 + kocka2);
        }
        private void btnPlati50_Click(object sender, EventArgs e)
        {
            igraci[naPotezu].Novac -= 50;
            IzadjiIzZatvora(igraci[naPotezu]);
        }
        private void btnIskoristiKarticu_Click(object sender, EventArgs e)
        {
            if (igraci[naPotezu].Kartice.Count > 0)
            {
                igraci[naPotezu].Kartice.RemoveAt(0);
                IzadjiIzZatvora(igraci[naPotezu]);
            }
            else MessageBox.Show("Nemate karticu za izlazak iz zatvora!", "Zatvor",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    parking -= karta.Vrednost;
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
                    int naParking = 0;
                    if (igrac.Pozicija == 2 || igrac.Pozicija == 17 || igrac.Pozicija == 33) //drzavna blagajna
                    {
                        naParking = igrac.UkupanBrojKuca * 40 + igrac.UkupanBrojHotela * 115;
                    }
                    else //sansa
                    {
                        naParking = igrac.UkupanBrojKuca * 25 + igrac.UkupanBrojHotela * 100;
                    }
                    parking += naParking;
                    igrac.Novac -= naParking;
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

        private void pnlNekretnine_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int sirina = 80, visina = 110, razmak = 65;
            int kolone = (pnlNekretnine.Width + razmak) / (sirina + razmak);

            for (int i = 0; i < igraci[naPotezu].Nekretnine.Count; i++)
            {
                int x = (i % kolone) * (sirina + razmak);
                int y = (i / kolone) * (visina + razmak);
                Polje kartica = igraci[naPotezu].Nekretnine[i];

                NacrtajKarticu(g, x, y, kartica);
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
            g.DrawString(kartica.Naziv, font, Brushes.Black, x + 5, y + 8);
        }
        #endregion

        void PrikaziStanjeIgraca()
        {
            lblIspisPoteza.Text = $"Na potezu je: {igraci[naPotezu].Ime}";
            lblIspisNovca.Text = $"Trenutno stanje novca: {igraci[naPotezu].Novac}";
            lblKarticeZaZatvor.Text = $"Broj kartica za izlazak\n iz zatvora: {igraci[naPotezu].Kartice.Count}";
            pnlNekretnine.Refresh();
            Invalidate();//nesto od ova tri radi da bi se crtale kucice lepo svaki put ali nz koje i vise sam umorna tkd tjt ostace sva tri
            Refresh();
            Update();
        }

        #region Kraj
        void ProveriBankrot()
        {
            foreach (Igrac i in igraci)
            {
                if (!i.NemaPara && i.Novac <= 0)
                {
                    i.NemaPara = true;
                    foreach (Polje p in i.Nekretnine)
                    {
                        p.Vlasnik = null;
                        p.BrojKuca = 0;
                        p.BrojHotela = 0;
                    }
                    i.Nekretnine.Clear();
                    i.SetNekretnina.Clear();
                    i.Pbx.Visible = false;
                    MessageBox.Show(i.Ime + " je bankrotirao!", "Bankrot",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
        Igrac Pobednik()
        {
            Igrac pobednik = null;//niko jos nije pobedio;
            int prezivljavaju = 0;
            foreach (var i in igraci)
            {
                if (i.NemaPara == false)
                {
                    prezivljavaju++;
                    pobednik = i;
                }
            }
            if (prezivljavaju > 1) return null;
            return pobednik;
        }
        void KrajIgre(Igrac p)
        {
            btnKocke.Enabled = false;
            Kraj kraj = new Kraj(p);
            kraj.ShowDialog();
            this.Hide();///PROVERITI DAL JE OKEJ
        }
        #endregion

        #region Kucice
        private void btnkupiKucicuHotel_Click(object sender, EventArgs e)
        {
            int indeksNekretnine = lbxNekretnine.SelectedIndex;
            if (indeksNekretnine == -1)
            {
                MessageBox.Show("Niste selektovali nekretninu na kojoj želite da gradite", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Polje nekretnina = igraci[naPotezu].SetNekretnina[lbxNekretnine.SelectedIndex];

            if (nekretnina.BrojHotela > 0)
            {
                MessageBox.Show("Ne možete postaviti hotel na ovo polje. Na jednom polju ne sme postojati više od jednog hotela.",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (Polje p in poljaPoBojama[nekretnina.Boja])
            {
                if (p.BrojKuca < nekretnina.BrojKuca)
                {
                    MessageBox.Show("Ne možete postaviti kućicu na ovo polje. Kućice moraju biti ravnomerno " +
                    "rasporedjene po poljima iste boje. (npr ne sme postojati set polja ne kome su kućice" +
                    "rasporedjene 2 2 4 vec mora biti 2 3 3", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (igraci[naPotezu].Novac < nekretnina.CenaKucaIHotela)
            {
                MessageBox.Show("Nemate dovoljno novca za gradnju. Cena je " + nekretnina.CenaKucaIHotela + ".",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (nekretnina.BrojKuca == 4)
            {
                nekretnina.DodajHotel(nekretnina.SveCeneRente[5]);
                PrikaziStanjeIgraca();
                return;
            }
            nekretnina.DodajKucicu(nekretnina.SveCeneRente[nekretnina.BrojKuca + 1]);
            PrikaziStanjeIgraca();
        }
        void NacrtajKucice(int brKucica, Graphics g, int indeksPolja, object sender)
        {
            PictureBox pbx = (PictureBox)sender;
            SolidBrush cetkaSpolja = new SolidBrush(Color.DarkGreen);
            SolidBrush cetkaUnutra = new SolidBrush(Color.Green);
            for (int i = 0; i < brKucica; i++)
            {
                if (indeksPolja < 10 || (indeksPolja > 20 && indeksPolja < 30))//horizontalna polja
                {
                    g.FillRectangle(cetkaSpolja, i * pbx.Width / 4, 0, pbx.Height, pbx.Height);
                    g.FillRectangle(cetkaUnutra, i * pbx.Width / 4 + 1, 1, pbx.Height - 2, pbx.Height - 2);
                }
                else
                {
                    g.FillRectangle(cetkaSpolja, 0, i * pbx.Height / 4, pbx.Width, pbx.Width);
                    g.FillRectangle(cetkaUnutra, 1, i * pbx.Height / 4 + 1, pbx.Width - 2, pbx.Width - 2);
                }
            }
        }
        void NacrtajHotel(Graphics g, int indeksPolja, object sender)
        {
            PictureBox pbx = (PictureBox)sender;
            SolidBrush cetkaSpolja = new SolidBrush(Color.DarkRed);
            SolidBrush cetkaUnutra = new SolidBrush(Color.Red);
            if (indeksPolja < 10 || (indeksPolja > 20 && indeksPolja < 30))
            {
                g.FillRectangle(cetkaSpolja, pbx.Width / 4, 0, pbx.Height, pbx.Height);
                g.FillRectangle(cetkaUnutra, pbx.Width / 4 + 1, 1, pbx.Height - 2, pbx.Height - 2);
            }
            else
            {
                g.FillRectangle(cetkaSpolja, 0, pbx.Height / 4, pbx.Width, pbx.Width);
                g.FillRectangle(cetkaUnutra, 1, pbx.Height / 4 + 1, pbx.Width - 2, pbx.Width - 2);
            }
        }
        private void lbxNekretnine_SelectedIndexChanged(object sender, EventArgs e)// da se refresuje
        {
            PrikaziStanjeIgraca();
        }

        void NacrtajKucicuIliHotel(int indeksPolja, object sender, PaintEventArgs e)
        {
            Polje polje = poljaTable[indeksPolja];

            if (polje.BrojHotela > 0)
                NacrtajHotel(e.Graphics, indeksPolja, sender);
            else
                NacrtajKucice(polje.BrojKuca, e.Graphics, indeksPolja, sender);
        }
        private void pbxPopJoca_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(1, sender, e);
        }

        private void pbxPopMihailo_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(3, sender, e);
        }

        private void pbxMilos_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(6, sender, e);
        }

        private void pbxSimanovci_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(8, sender, e);
        }

        private void pbxZvonko_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(9, sender, e);
        }

        private void pbxKetovic_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(11, sender, e);
        }

        private void pbxAna_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(13, sender, e);
        }

        private void pbxSofija_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(14, sender, e);
        }

        private void pbxPetarI_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(16, sender, e);
        }

        private void pbxLuka_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(18, sender, e);
        }

        private void pbxMladic_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(19, sender, e);
        }

        private void pbxVasilije_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(21, sender, e);
        }

        private void pbxAndrej_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(23, sender, e);
        }

        private void pbxPavel_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(24, sender, e);
        }

        private void pbxDjordje_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(26, sender, e);
        }

        private void pbxAntovic_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(27, sender, e);
        }

        private void pbxIvan_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(29, sender, e);
        }

        private void pbxMihailo_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(31, sender, e);
        }

        private void pbxSreten_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(32, sender, e);
        }

        private void pbxLazar_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(34, sender, e);
        }

        private void pbxSavic_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(37, sender, e);
        }

        private void pbxMiona_Paint(object sender, PaintEventArgs e)
        {
            NacrtajKucicuIliHotel(39, sender, e);
        }

        #endregion
    }
}