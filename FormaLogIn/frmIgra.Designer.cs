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
            btnKocke.Location = new Point(72, 268);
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
            pbxKocka1.Location = new Point(26, 176);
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
            pbxKocka2.Location = new Point(120, 176);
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
            lblIspisStanja.Font = new Font("Showcard Gothic", 9F);
            lblIspisStanja.Location = new Point(5, 21);
            lblIspisStanja.Name = "lblIspisStanja";
            lblIspisStanja.Size = new Size(0, 15);
            lblIspisStanja.TabIndex = 4;
            // 
            // lblIspisPoteza
            // 
            lblIspisPoteza.AutoSize = true;
            lblIspisPoteza.Font = new Font("Showcard Gothic", 9F);
            lblIspisPoteza.Location = new Point(10, 9);
            lblIspisPoteza.MinimumSize = new Size(88, 38);
            lblIspisPoteza.Name = "lblIspisPoteza";
            lblIspisPoteza.Size = new Size(88, 38);
            lblIspisPoteza.TabIndex = 5;
            // 
            // lblIspisNovca
            // 
            lblIspisNovca.AutoSize = true;
            lblIspisNovca.Font = new Font("Showcard Gothic", 9F);
            lblIspisNovca.Location = new Point(10, 47);
            lblIspisNovca.MinimumSize = new Size(88, 38);
            lblIspisNovca.Name = "lblIspisNovca";
            lblIspisNovca.Size = new Size(88, 38);
            lblIspisNovca.TabIndex = 6;
            // 
            // pnlNekretnine
            // 
            pnlNekretnine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlNekretnine.Location = new Point(951, 49);
            pnlNekretnine.Margin = new Padding(3, 2, 3, 2);
            pnlNekretnine.Name = "pnlNekretnine";
            pnlNekretnine.Size = new Size(390, 610);
            pnlNekretnine.TabIndex = 8;
            pnlNekretnine.Paint += pnlNekretnine_Paint;
            // 
            // btnPlati50
            // 
            btnPlati50.Location = new Point(42, 547);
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
            btnIskoristiKarticu.Location = new Point(42, 615);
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
            btnkupiKucicuHotel.Location = new Point(42, 496);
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
            lbxNekretnine.Location = new Point(14, 394);
            lbxNekretnine.Name = "lbxNekretnine";
            lbxNekretnine.Size = new Size(204, 79);
            lbxNekretnine.TabIndex = 12;
            lbxNekretnine.SelectedIndexChanged += lbxNekretnine_SelectedIndexChanged;
            // 
            // lblKarticeZaZatvor
            // 
            lblKarticeZaZatvor.AutoSize = true;
            lblKarticeZaZatvor.Font = new Font("Showcard Gothic", 9F);
            lblKarticeZaZatvor.Location = new Point(10, 85);
            lblKarticeZaZatvor.MinimumSize = new Size(88, 38);
            lblKarticeZaZatvor.Name = "lblKarticeZaZatvor";
            lblKarticeZaZatvor.Size = new Size(88, 38);
            lblKarticeZaZatvor.TabIndex = 13;
            // 
            // pnlPrikazHotelaKuca
            // 
            pnlPrikazHotelaKuca.BackColor = Color.Transparent;
            pnlPrikazHotelaKuca.Location = new Point(26, 294);
            pnlPrikazHotelaKuca.Margin = new Padding(3, 2, 3, 2);
            pnlPrikazHotelaKuca.Name = "pnlPrikazHotelaKuca";
            pnlPrikazHotelaKuca.Size = new Size(192, 88);
            pnlPrikazHotelaKuca.TabIndex = 15;
            pnlPrikazHotelaKuca.Paint += pnlPrikazHotelaKuca_Paint;
            // 
            // pbxTabla
            // 
            pbxTabla.Image = Properties.Resources.tabla;
            pbxTabla.Location = new Point(235, 9);
            pbxTabla.Margin = new Padding(3, 2, 3, 2);
            pbxTabla.Name = "pbxTabla";
            pbxTabla.Size = new Size(700, 700);
            pbxTabla.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxTabla.TabIndex = 0;
            pbxTabla.TabStop = false;
            // 
            // lblKuceHoteli
            // 
            lblKuceHoteli.AutoSize = true;
            lblKuceHoteli.Location = new Point(10, 362);
            lblKuceHoteli.Name = "lblKuceHoteli";
            lblKuceHoteli.Size = new Size(0, 15);
            lblKuceHoteli.TabIndex = 0;
            // 
            // frmIgra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(1370, 749);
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
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmIgra";
            Text = "NAJBOLJI MONOPOL";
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