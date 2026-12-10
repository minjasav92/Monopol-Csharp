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
            pictureBox1 = new PictureBox();
            tmrIzlazak = new System.Windows.Forms.Timer(components);
            pbxSlikaFigurice = new PictureBox();
            lblPobednik = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxSlikaFigurice).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.IMG_9140__1_;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(797, 429);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tmrIzlazak
            // 
            tmrIzlazak.Tick += tmrIzlazak_Tick;
            // 
            // pbxSlikaFigurice
            // 
            pbxSlikaFigurice.BackColor = Color.Transparent;
            pbxSlikaFigurice.Location = new Point(343, 167);
            pbxSlikaFigurice.Name = "pbxSlikaFigurice";
            pbxSlikaFigurice.Size = new Size(125, 62);
            pbxSlikaFigurice.TabIndex = 1;
            pbxSlikaFigurice.TabStop = false;            // 
            // lblPobednik
            // 
            lblPobednik.AutoSize = true;
            lblPobednik.BackColor = Color.Transparent;
            lblPobednik.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPobednik.Location = new Point(333, 283);
            lblPobednik.Name = "lblPobednik";
            lblPobednik.Size = new Size(146, 18);
            lblPobednik.TabIndex = 2;
            lblPobednik.Text = "POBEDNIK IGRE JE:";
            // 
            // Kraj
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPobednik);
            Controls.Add(pbxSlikaFigurice);
            Controls.Add(pictureBox1);
            Name = "Kraj";
            Text = "Kraj";
            Load += Kraj_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxSlikaFigurice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer tmrIzlazak;
        private PictureBox pbxSlikaFigurice;
        private Label lblPobednik;
    }
}