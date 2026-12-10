namespace Monopol
{
    partial class Kraj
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
            pbxSlavlje = new PictureBox();
            tmrIzlazak = new System.Windows.Forms.Timer(components);
            pbxSlikaFigurice = new PictureBox();
            lblPobednik = new Label();
            lblImePobednika = new Label();
            btnZatvori = new Button();
            ((System.ComponentModel.ISupportInitialize)pbxSlavlje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxSlikaFigurice).BeginInit();
            SuspendLayout();
            // 
            // pbxSlavlje
            // 
            pbxSlavlje.Image = Properties.Resources.IMG_9140__1_;
            pbxSlavlje.Location = new Point(0, 0);
            pbxSlavlje.Margin = new Padding(3, 2, 3, 2);
            pbxSlavlje.Name = "pbxSlavlje";
            pbxSlavlje.Size = new Size(697, 322);
            pbxSlavlje.SizeMode = PictureBoxSizeMode.Zoom;
            pbxSlavlje.TabIndex = 0;
            pbxSlavlje.TabStop = false;
            // 
            // tmrIzlazak
            // 
            tmrIzlazak.Tick += tmrIzlazak_Tick;
            // 
            // pbxSlikaFigurice
            // 
            pbxSlikaFigurice.BackColor = Color.Transparent;
            pbxSlikaFigurice.Location = new Point(265, 87);
            pbxSlikaFigurice.Margin = new Padding(3, 2, 3, 2);
            pbxSlikaFigurice.Name = "pbxSlikaFigurice";
            pbxSlikaFigurice.Size = new Size(160, 123);
            pbxSlikaFigurice.SizeMode = PictureBoxSizeMode.Zoom;
            pbxSlikaFigurice.TabIndex = 1;
            pbxSlikaFigurice.TabStop = false;
            // 
            // lblPobednik
            // 
            lblPobednik.AutoSize = true;
            lblPobednik.BackColor = Color.Transparent;
            lblPobednik.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPobednik.Location = new Point(291, 212);
            lblPobednik.Name = "lblPobednik";
            lblPobednik.Size = new Size(120, 15);
            lblPobednik.TabIndex = 2;
            lblPobednik.Text = "POBEDNIK IGRE JE:";
            // 
            // lblImePobednika
            // 
            lblImePobednika.AutoSize = true;
            lblImePobednika.BackColor = Color.Transparent;
            lblImePobednika.Font = new Font("Showcard Gothic", 20F);
            lblImePobednika.Location = new Point(301, 227);
            lblImePobednika.Name = "lblImePobednika";
            lblImePobednika.Size = new Size(95, 33);
            lblImePobednika.TabIndex = 3;
            lblImePobednika.Text = "IGRAC";
            // 
            // btnZatvori
            // 
            btnZatvori.BackColor = SystemColors.Control;
            btnZatvori.Font = new Font("Showcard Gothic", 9F);
            btnZatvori.Location = new Point(517, 281);
            btnZatvori.Name = "btnZatvori";
            btnZatvori.Size = new Size(114, 31);
            btnZatvori.TabIndex = 4;
            btnZatvori.Text = "Ugasi program";
            btnZatvori.UseVisualStyleBackColor = false;
            btnZatvori.Click += btnZatvori_Click;
            // 
            // Kraj
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btnZatvori);
            Controls.Add(lblImePobednika);
            Controls.Add(lblPobednik);
            Controls.Add(pbxSlikaFigurice);
            Controls.Add(pbxSlavlje);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Kraj";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kraj";
            Load += Kraj_Load;
            ((System.ComponentModel.ISupportInitialize)pbxSlavlje).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxSlikaFigurice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbxSlavlje;
        private System.Windows.Forms.Timer tmrIzlazak;
        private PictureBox pbxSlikaFigurice;
        private Label lblPobednik;
        private Label lblImePobednika;
        private Button btnZatvori;
    }
}