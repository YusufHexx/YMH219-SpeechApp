namespace KonusmaAsistani
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpMetinSes = new GroupBox();
            lblMetin = new Label();
            txtOkunacakMetin = new RichTextBox();
            btnSeslendir = new Button();
            btnDuraklat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            lblSesDurumu = new Label();
            grpKonusmaTani = new GroupBox();
            lblKonusma = new Label();
            this.txtTaninmisMetin = new RichTextBox();
            this.btnDinlemeyiBaslat = new Button();
            this.btnDinlemeyiDurdur = new Button();
            this.btnKonusmaTemizle = new Button();
            this.lblMikrofonDurumu = new Label();
            lblGenelDurum = new Label();
            grpMetinSes.SuspendLayout();
            grpKonusmaTani.SuspendLayout();
            SuspendLayout();
            // 
            // grpMetinSes
            // 
            grpMetinSes.Controls.Add(lblSesDurumu);
            grpMetinSes.Controls.Add(btnTemizle);
            grpMetinSes.Controls.Add(btnDurdur);
            grpMetinSes.Controls.Add(btnDuraklat);
            grpMetinSes.Controls.Add(btnSeslendir);
            grpMetinSes.Controls.Add(txtOkunacakMetin);
            grpMetinSes.Controls.Add(lblMetin);
            grpMetinSes.Location = new Point(30, 28);
            grpMetinSes.Name = "grpMetinSes";
            grpMetinSes.Size = new Size(417, 309);
            grpMetinSes.TabIndex = 0;
            grpMetinSes.TabStop = false;
            grpMetinSes.Text = "Metni Sese Dönüştür";
            // 
            // lblMetin
            // 
            lblMetin.AutoSize = true;
            lblMetin.Location = new Point(16, 31);
            lblMetin.Name = "lblMetin";
            lblMetin.Size = new Size(97, 15);
            lblMetin.TabIndex = 0;
            lblMetin.Text = "Okunacak Metin:";
            // 
            // txtOkunacakMetin
            // 
            txtOkunacakMetin.Location = new Point(17, 58);
            txtOkunacakMetin.Name = "txtOkunacakMetin";
            txtOkunacakMetin.Size = new Size(373, 107);
            txtOkunacakMetin.TabIndex = 1;
            txtOkunacakMetin.Text = "";
            // 
            // btnSeslendir
            // 
            btnSeslendir.Location = new Point(16, 171);
            btnSeslendir.Name = "btnSeslendir";
            btnSeslendir.Size = new Size(75, 23);
            btnSeslendir.TabIndex = 2;
            btnSeslendir.Text = "Başlat";
            btnSeslendir.UseVisualStyleBackColor = true;
            // 
            // btnDuraklat
            // 
            btnDuraklat.Location = new Point(264, 171);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(75, 23);
            btnDuraklat.TabIndex = 3;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(17, 211);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(75, 23);
            btnDurdur.TabIndex = 4;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(264, 211);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(75, 23);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // lblSesDurumu
            // 
            lblSesDurumu.AutoSize = true;
            lblSesDurumu.Location = new Point(27, 278);
            lblSesDurumu.Name = "lblSesDurumu";
            lblSesDurumu.Size = new Size(34, 15);
            lblSesDurumu.TabIndex = 6;
            lblSesDurumu.Text = "Hazır";
            // 
            // grpKonusmaTani
            // 
            grpKonusmaTani.Controls.Add(this.lblMikrofonDurumu);
            grpKonusmaTani.Controls.Add(this.btnKonusmaTemizle);
            grpKonusmaTani.Controls.Add(this.btnDinlemeyiDurdur);
            grpKonusmaTani.Controls.Add(this.btnDinlemeyiBaslat);
            grpKonusmaTani.Controls.Add(this.txtTaninmisMetin);
            grpKonusmaTani.Controls.Add(lblKonusma);
            grpKonusmaTani.Location = new Point(461, 39);
            grpKonusmaTani.Name = "grpKonusmaTani";
            grpKonusmaTani.Size = new Size(327, 298);
            grpKonusmaTani.TabIndex = 1;
            grpKonusmaTani.TabStop = false;
            grpKonusmaTani.Text = "Konuşmayı Sese Dönüştür";
            // 
            // lblKonusma
            // 
            lblKonusma.AutoSize = true;
            lblKonusma.Location = new Point(9, 24);
            lblKonusma.Name = "lblKonusma";
            lblKonusma.Size = new Size(104, 15);
            lblKonusma.TabIndex = 0;
            lblKonusma.Text = "Tanınan Konuşma:";
            // 
            // txtTaninmisMetin
            // 
            this.txtTaninmisMetin.Location = new Point(8, 48);
            this.txtTaninmisMetin.Name = "txtTaninmisMetin";
            this.txtTaninmisMetin.Size = new Size(298, 87);
            this.txtTaninmisMetin.TabIndex = 1;
            this.txtTaninmisMetin.Text = "";
            // 
            // btnDinlemeyiBaslat
            // 
            this.btnDinlemeyiBaslat.Location = new Point(9, 150);
            this.btnDinlemeyiBaslat.Name = "btnDinlemeyiBaslat";
            this.btnDinlemeyiBaslat.Size = new Size(123, 23);
            this.btnDinlemeyiBaslat.TabIndex = 2;
            this.btnDinlemeyiBaslat.Text = "Dinlemeyi Başlat";
            this.btnDinlemeyiBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeyiDurdur
            // 
            this.btnDinlemeyiDurdur.Location = new Point(176, 150);
            this.btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            this.btnDinlemeyiDurdur.Size = new Size(120, 23);
            this.btnDinlemeyiDurdur.TabIndex = 3;
            this.btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            this.btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            // 
            // btnKonusmaTemizle
            // 
            this.btnKonusmaTemizle.Location = new Point(9, 200);
            this.btnKonusmaTemizle.Name = "btnKonusmaTemizle";
            this.btnKonusmaTemizle.Size = new Size(86, 23);
            this.btnKonusmaTemizle.TabIndex = 4;
            this.btnKonusmaTemizle.Text = "Temizle";
            this.btnKonusmaTemizle.UseVisualStyleBackColor = true;
            // 
            // lblMikrofonDurumu
            // 
            this.lblMikrofonDurumu.AutoSize = true;
            this.lblMikrofonDurumu.Location = new Point(18, 245);
            this.lblMikrofonDurumu.Name = "lblMikrofonDurumu";
            this.lblMikrofonDurumu.Size = new Size(113, 15);
            this.lblMikrofonDurumu.TabIndex = 5;
            this.lblMikrofonDurumu.Text = "Mikrofon hazır değil";
            // 
            // lblGenelDurum
            // 
            lblGenelDurum.AutoSize = true;
            lblGenelDurum.Location = new Point(258, 370);
            lblGenelDurum.Name = "lblGenelDurum";
            lblGenelDurum.Size = new Size(92, 15);
            lblGenelDurum.TabIndex = 2;
            lblGenelDurum.Text = "Uygulama hazır.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblGenelDurum);
            Controls.Add(grpKonusmaTani);
            Controls.Add(grpMetinSes);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Sesli Metin Uygulaması";
            grpMetinSes.ResumeLayout(false);
            grpMetinSes.PerformLayout();
            grpKonusmaTani.ResumeLayout(false);
            grpKonusmaTani.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpMetinSes;
        private Label lblSesDurumu;
        private Button btnTemizle;
        private Button btnDurdur;
        private Button btnDuraklat;
        private Button btnSeslendir;
        private RichTextBox txtOkunacakMetin;
        private Label lblMetin;
        private GroupBox grpKonusmaTani;
        private Label lblKonusma;
        private Label lblGenelDurum;
        private RichTextBox txtTaninmisMetin;
        private Button btnDinlemeyiBaslat;
        private Button btnDinlemeyiDurdur;
        private Button btnKonusmaTemizle;
        private Label lblMikrofonDurumu;
    }
}
