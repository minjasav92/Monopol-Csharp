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
            pnlPrikazHotelaKuca = new FlowLayoutPanel();
            pbxTabla = new PictureBox();
            lblKuceHoteli = new Label();
            ((System.ComponentModel.ISupportInitialize)pbxKocka1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxTabla).BeginInit();
            SuspendLayout();
            // 
            // tmrKocka
            // 
            tmrKocka.Interval = 70;
            tmrKocka.Tick += tmrKocka_Tick;
            // 
            // btnKocke
            // 
            btnKocke.Location = new Point(78, 453);
            btnKocke.Name = "btnKocke";
            btnKocke.Size = new Size(94, 29);
            btnKocke.TabIndex = 1;
            btnKocke.Text = "Baci kockicu";
            btnKocke.UseVisualStyleBackColor = true;
            btnKocke.Click += btnKocke_Click;
            // 
            // pbxKocka1
            // 
            pbxKocka1.BackColor = Color.White;
            pbxKocka1.Location = new Point(25, 331);
            pbxKocka1.Name = "pbxKocka1";
            pbxKocka1.Size = new Size(101, 100);
            pbxKocka1.TabIndex = 2;
            pbxKocka1.TabStop = false;
            pbxKocka1.Paint += pbxKocka1_Paint;
            // 
            // pbxKocka2
            // 
            pbxKocka2.BackColor = Color.White;
            pbxKocka2.Location = new Point(133, 331);
            pbxKocka2.Name = "pbxKocka2";
            pbxKocka2.Size = new Size(101, 100);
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
            lblIspisStanja.Location = new Point(38, 31);
            lblIspisStanja.Name = "lblIspisStanja";
            lblIspisStanja.Size = new Size(0, 20);
            lblIspisStanja.TabIndex = 4;
            // 
            // lblIspisPoteza
            // 
            lblIspisPoteza.AutoSize = true;
            lblIspisPoteza.Location = new Point(43, 15);
            lblIspisPoteza.MinimumSize = new Size(101, 51);
            lblIspisPoteza.Name = "lblIspisPoteza";
            lblIspisPoteza.Size = new Size(101, 51);
            lblIspisPoteza.TabIndex = 5;
            // 
            // lblIspisNovca
            // 
            lblIspisNovca.AutoSize = true;
            lblIspisNovca.Location = new Point(25, 65);
            lblIspisNovca.MinimumSize = new Size(101, 51);
            lblIspisNovca.Name = "lblIspisNovca";
            lblIspisNovca.Size = new Size(101, 51);
            lblIspisNovca.TabIndex = 6;
            // 
            // pnlNekretnine
            // 
            pnlNekretnine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlNekretnine.Location = new Point(1093, 65);
            pnlNekretnine.Name = "pnlNekretnine";
            pnlNekretnine.Size = new Size(446, 813);
            pnlNekretnine.TabIndex = 8;
            pnlNekretnine.Paint += pnlNekretnine_Paint;
            // 
            // btnPlati50
            // 
            btnPlati50.Location = new Point(43, 825);
            btnPlati50.Margin = new Padding(3, 4, 3, 4);
            btnPlati50.Name = "btnPlati50";
            btnPlati50.Size = new Size(163, 71);
            btnPlati50.TabIndex = 9;
            btnPlati50.Text = "Plati 50 da izadjes iz zatvora";
            btnPlati50.UseVisualStyleBackColor = true;
            btnPlati50.Visible = false;
            btnPlati50.Click += btnPlati50_Click;
            // 
            // btnIskoristiKarticu
            // 
            btnIskoristiKarticu.Location = new Point(43, 916);
            btnIskoristiKarticu.Margin = new Padding(3, 4, 3, 4);
            btnIskoristiKarticu.Name = "btnIskoristiKarticu";
            btnIskoristiKarticu.Size = new Size(163, 71);
            btnIskoristiKarticu.TabIndex = 10;
            btnIskoristiKarticu.Text = "Iskoristi karticu za izlazak iz zatvora";
            btnIskoristiKarticu.UseVisualStyleBackColor = true;
            btnIskoristiKarticu.Visible = false;
            btnIskoristiKarticu.Click += btnIskoristiKarticu_Click;
            // 
            // btnkupiKucicuHotel
            // 
            btnkupiKucicuHotel.Location = new Point(43, 758);
            btnkupiKucicuHotel.Margin = new Padding(3, 4, 3, 4);
            btnkupiKucicuHotel.Name = "btnkupiKucicuHotel";
            btnkupiKucicuHotel.Size = new Size(163, 44);
            btnkupiKucicuHotel.TabIndex = 11;
            btnkupiKucicuHotel.Text = "Kupi kucicu/hotel";
            btnkupiKucicuHotel.UseVisualStyleBackColor = true;
            btnkupiKucicuHotel.Click += btnkupiKucicuHotel_Click;
            // 
            // lbxNekretnine
            // 
            lbxNekretnine.FormattingEnabled = true;
            lbxNekretnine.Location = new Point(11, 622);
            lbxNekretnine.Margin = new Padding(3, 4, 3, 4);
            lbxNekretnine.Name = "lbxNekretnine";
            lbxNekretnine.Size = new Size(233, 104);
            lbxNekretnine.TabIndex = 12;
            // 
            // lblKarticeZaZatvor
            // 
            lblKarticeZaZatvor.AutoSize = true;
            lblKarticeZaZatvor.Location = new Point(38, 155);
            lblKarticeZaZatvor.MinimumSize = new Size(101, 51);
            lblKarticeZaZatvor.Name = "lblKarticeZaZatvor";
            lblKarticeZaZatvor.Size = new Size(101, 51);
            lblKarticeZaZatvor.TabIndex = 13;
            // 
            // pnlPrikazHotelaKuca
            // 
            pnlPrikazHotelaKuca.BackColor = Color.Transparent;
            pnlPrikazHotelaKuca.Location = new Point(25, 488);
            pnlPrikazHotelaKuca.Name = "pnlPrikazHotelaKuca";
            pnlPrikazHotelaKuca.Size = new Size(219, 118);
            pnlPrikazHotelaKuca.TabIndex = 15;
            pnlPrikazHotelaKuca.Paint += pnlPrikazHotelaKuca_Paint;
            // 
            // pbxTabla
            // 
            pbxTabla.Image = Properties.Resources.tabla;
            pbxTabla.Location = new Point(269, 12);
            pbxTabla.Name = "pbxTabla";
            pbxTabla.Size = new Size(800, 933);
            pbxTabla.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxTabla.TabIndex = 0;
            pbxTabla.TabStop = false;
            // 
            // lblKuceHoteli
            // 
            lblKuceHoteli.AutoSize = true;
            lblKuceHoteli.Location = new Point(11, 483);
            lblKuceHoteli.Name = "lblKuceHoteli";
            lblKuceHoteli.Size = new Size(0, 20);
            lblKuceHoteli.TabIndex = 0;
            // 
            // frmIgra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(1566, 1055);
            Controls.Add(lblKuceHoteli);
            Controls.Add(pnlPrikazHotelaKuca);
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
            MinimizeBox = false;
            Name = "frmIgra";
            Text = "frmIgra";
            WindowState = FormWindowState.Maximized;
            Load += frmIgra_Load;
            ((System.ComponentModel.ISupportInitialize)pbxKocka1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxKocka2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private FlowLayoutPanel pnlPrikazHotelaKuca;
        private PictureBox pbxTabla;
        private Label lblKuceHoteli;
        private FlowLayoutPanel flowLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel4;
        private FlowLayoutPanel flowLayoutPanel5;
        private FlowLayoutPanel flowLayoutPanel6;
        private FlowLayoutPanel flowLayoutPanel7;
        private FlowLayoutPanel flowLayoutPanel8;
        private FlowLayoutPanel flowLayoutPanel9;
        private FlowLayoutPanel flowLayoutPanel10;
        private FlowLayoutPanel flowLayoutPanel11;
        private FlowLayoutPanel flowLayoutPanel12;
        private FlowLayoutPanel flowLayoutPanel13;
        private FlowLayoutPanel flowLayoutPanel14;
        private FlowLayoutPanel flowLayoutPanel15;
        private FlowLayoutPanel flowLayoutPanel16;
        private FlowLayoutPanel flowLayoutPanel17;
        private FlowLayoutPanel flowLayoutPanel18;
        private FlowLayoutPanel flowLayoutPanel19;
        private FlowLayoutPanel flowLayoutPanel20;
        private FlowLayoutPanel flowLayoutPanel21;
        private FlowLayoutPanel flowLayoutPanel22;
    }
}