using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Monopol
{
    partial class Kraj : Form
    {
        Igrac p;

        public Kraj(Igrac p)
        {
            InitializeComponent();
            this.p = p;

        }

        private void Kraj_Load(object sender, EventArgs e)
        {

            SoundPlayer muzika = new SoundPlayer("muzikica.wav");
            muzika.PlayLooping();
            this.Opacity = 0;
            Image slikaFigurice = p.SlikaFigurice;
            pbxSlikaFigurice.Image = slikaFigurice;
            pbxSlikaFigurice.SizeMode = PictureBoxSizeMode.Zoom;
            tmrIzlazak.Interval = 100;
            tmrIzlazak.Start();
        }

        private void tmrIzlazak_Tick(object sender, EventArgs e)
        {
            this.Opacity += 0.05;

            if (this.Opacity >= 1)
            {
                this.Opacity = 1;
                tmrIzlazak.Stop();
            }
        }

 
    }
}
