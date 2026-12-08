namespace Monopol
{
    partial class frmIgra
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbxTabla = new PictureBox();
            tmrKocka = new System.Windows.Forms.Timer(components);
            btnKocke = new Button();
            pbxKocka1 = new PictureBox();
            pbxKocka2 = new PictureBox();
            tmrKretanje = new System.Windows.Forms.Timer(components);
            lblIspisStanja = new Label();
            lblIspisPoteza = new Label();
            lblIspisNovca = new Label();
            pnlNekretnine = new Panel();
            btnPlati50 = new Button();
            btnIskoristiKarticu = new Button();
            btnkupiKucicuHotel = new Button();
            lbxNekretnine = new ListBox();
            lblKarticeZaZatvor = new Label();
            ((System.ComponentModel.ISupportInitialize)pbxTabla).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka2).BeginInit();
            SuspendLayout();
            // 
            // pbxTabla
            // 
            pbxTabla.Image = Properties.Resources.tabla;
            pbxTabla.Location = new Point(222, 2);
            pbxTabla.Margin = new Padding(3, 2, 3, 2);
            pbxTabla.Name = "pbxTabla";
            pbxTabla.Size = new Size(700, 700);
            pbxTabla.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxTabla.TabIndex = 0;
            pbxTabla.TabStop = false;
            // 
            // tmrKocka
            // 
            tmrKocka.Interval = 70;
            tmrKocka.Tick += tmrKocka_Tick;
            // 
            // btnKocke
            // 
            btnKocke.Location = new Point(68, 340);
            btnKocke.Margin = new Padding(3, 2, 3, 2);
            btnKocke.Name = "btnKocke";
            btnKocke.Size = new Size(82, 22);
            btnKocke.TabIndex = 1;
            btnKocke.Text = "Baci kockicu";
            btnKocke.UseVisualStyleBackColor = true;
            btnKocke.Click += btnKocke_Click;
            // 
            // pbxKocka1
            // 
            pbxKocka1.BackColor = Color.White;
            pbxKocka1.Location = new Point(22, 248);
            pbxKocka1.Margin = new Padding(3, 2, 3, 2);
            pbxKocka1.Name = "pbxKocka1";
            pbxKocka1.Size = new Size(88, 75);
            pbxKocka1.TabIndex = 2;
            pbxKocka1.TabStop = false;
            pbxKocka1.Paint += pbxKocka1_Paint;
            // 
            // pbxKocka2
            // 
            pbxKocka2.BackColor = Color.White;
            pbxKocka2.Location = new Point(116, 248);
            pbxKocka2.Margin = new Padding(3, 2, 3, 2);
            pbxKocka2.Name = "pbxKocka2";
            pbxKocka2.Size = new Size(88, 75);
            pbxKocka2.TabIndex = 3;
            pbxKocka2.TabStop = false;
            pbxKocka2.Paint += pbxKocka2_Paint;
            // 
            // tmrKretanje
            // 
            tmrKretanje.Interval = 200;
            tmrKretanje.Tick += tmrKretanje_Tick;
            // 
            // lblIspisStanja
            // 
            lblIspisStanja.AutoSize = true;
            lblIspisStanja.Location = new Point(33, 23);
            lblIspisStanja.Name = "lblIspisStanja";
            lblIspisStanja.Size = new Size(0, 15);
            lblIspisStanja.TabIndex = 4;
            // 
            // lblIspisPoteza
            // 
            lblIspisPoteza.AutoSize = true;
            lblIspisPoteza.Location = new Point(38, 11);
            lblIspisPoteza.MinimumSize = new Size(88, 38);
            lblIspisPoteza.Name = "lblIspisPoteza";
            lblIspisPoteza.Size = new Size(88, 38);
            lblIspisPoteza.TabIndex = 5;
            // 
            // lblIspisNovca
            // 
            lblIspisNovca.AutoSize = true;
            lblIspisNovca.Location = new Point(33, 49);
            lblIspisNovca.MinimumSize = new Size(88, 38);
            lblIspisNovca.Name = "lblIspisNovca";
            lblIspisNovca.Size = new Size(88, 38);
            lblIspisNovca.TabIndex = 6;
            // 
            // pnlNekretnine
            // 
            pnlNekretnine.Location = new Point(928, 49);
            pnlNekretnine.Margin = new Padding(3, 2, 3, 2);
            pnlNekretnine.Name = "pnlNekretnine";
            pnlNekretnine.Size = new Size(418, 610);
            pnlNekretnine.TabIndex = 8;
            pnlNekretnine.Paint += pnlNekretnine_Paint;
            // 
            // btnPlati50
            // 
            btnPlati50.Location = new Point(38, 580);
            btnPlati50.Name = "btnPlati50";
            btnPlati50.Size = new Size(143, 53);
            btnPlati50.TabIndex = 9;
            btnPlati50.Text = "Plati 50 da izadjes iz zatvora";
            btnPlati50.UseVisualStyleBackColor = true;
            btnPlati50.Visible = false;
            btnPlati50.Click += btnPlati50_Click;
            // 
            // btnIskoristiKarticu
            // 
            btnIskoristiKarticu.Location = new Point(38, 639);
            btnIskoristiKarticu.Name = "btnIskoristiKarticu";
            btnIskoristiKarticu.Size = new Size(143, 53);
            btnIskoristiKarticu.TabIndex = 10;
            btnIskoristiKarticu.Text = "Iskoristi karticu za izlazak iz zatvora";
            btnIskoristiKarticu.UseVisualStyleBackColor = true;
            btnIskoristiKarticu.Visible = false;
            btnIskoristiKarticu.Click += btnIskoristiKarticu_Click;
            // 
            // btnkupiKucicuHotel
            // 
            btnkupiKucicuHotel.Location = new Point(38, 517);
            btnkupiKucicuHotel.Name = "btnkupiKucicuHotel";
            btnkupiKucicuHotel.Size = new Size(143, 33);
            btnkupiKucicuHotel.TabIndex = 11;
            btnkupiKucicuHotel.Text = "Kupi kucicu/hotel";
            btnkupiKucicuHotel.UseVisualStyleBackColor = true;
            btnkupiKucicuHotel.Click += btnkupiKucicuHotel_Click;
            // 
            // lbxNekretnine
            // 
            lbxNekretnine.FormattingEnabled = true;
            lbxNekretnine.Location = new Point(10, 426);
            lbxNekretnine.Name = "lbxNekretnine";
            lbxNekretnine.Size = new Size(204, 79);
            lbxNekretnine.TabIndex = 12;
            // 
            // lblKarticeZaZatvor
            // 
            lblKarticeZaZatvor.AutoSize = true;
            lblKarticeZaZatvor.Location = new Point(33, 116);
            lblKarticeZaZatvor.MinimumSize = new Size(88, 38);
            lblKarticeZaZatvor.Name = "lblKarticeZaZatvor";
            lblKarticeZaZatvor.Size = new Size(88, 38);
            lblKarticeZaZatvor.TabIndex = 13;
            // 
            // frmIgra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(1370, 749);
            Controls.Add(lblKarticeZaZatvor);
            Controls.Add(lbxNekretnine);
            Controls.Add(btnkupiKucicuHotel);
            Controls.Add(btnIskoristiKarticu);
            Controls.Add(btnPlati50);
            Controls.Add(pnlNekretnine);
            Controls.Add(lblIspisNovca);
            Controls.Add(lblIspisPoteza);
            Controls.Add(lblIspisStanja);
            Controls.Add(pbxKocka2);
            Controls.Add(pbxKocka1);
            Controls.Add(btnKocke);
            Controls.Add(pbxTabla);
            Margin = new Padding(3, 2, 3, 2);
            MinimizeBox = false;
            Name = "frmIgra";
            Text = "frmIgra";
            WindowState = FormWindowState.Maximized;
            Load += frmIgra_Load;
            ((System.ComponentModel.ISupportInitialize)pbxTabla).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbxTabla;
        private System.Windows.Forms.Timer tmrKocka;
        private Button btnKocke;
        private PictureBox pbxKocka1;
        private PictureBox pbxKocka2;
        private System.Windows.Forms.Timer tmrKretanje;
        private Label lblIspisStanja;
        private Label lblIspisPoteza;
        private Label lblIspisNovca;
        private Panel pnlNekretnine;
        private Button btnPlati50;
        private Button btnIskoristiKarticu;
        private Button button1;
        private Button btnkupiKucicuHotel;
        private ListBox lbxNekretnine;
        private Label lblKarticeZaZatvor;
    }
}