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
            lblSesDurumu = new Label();
            btnTemizle = new Button();
            btnDurdur = new Button();
            btnDuraklat = new Button();
            btnSeslendir = new Button();
            txtOkunacakMetin = new RichTextBox();
            lblMetin = new Label();
            grpKonusmaTani = new GroupBox();
            lblMikrofonDurumu = new Label();
            btnKonusmaTemizle = new Button();
            btnDinlemeyiDurdur = new Button();
            btnDinlemeyiBaslat = new Button();
            txtTaninmisMetin = new RichTextBox();
            lblKonusma = new Label();
            lblGenelDurum = new Label();
            trackBarHiz = new TrackBar();
            lblHiz = new Label();
            cmbSesler = new ComboBox();
            btnKaydet = new Button();
            grpMetinSes.SuspendLayout();
            grpKonusmaTani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarHiz).BeginInit();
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
            // lblSesDurumu
            // 
            lblSesDurumu.AutoSize = true;
            lblSesDurumu.Location = new Point(27, 278);
            lblSesDurumu.Name = "lblSesDurumu";
            lblSesDurumu.Size = new Size(34, 15);
            lblSesDurumu.TabIndex = 6;
            lblSesDurumu.Text = "Hazır";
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
            // btnDurdur
            // 
            btnDurdur.Location = new Point(17, 211);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(75, 23);
            btnDurdur.TabIndex = 4;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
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
            // btnSeslendir
            // 
            btnSeslendir.Location = new Point(16, 171);
            btnSeslendir.Name = "btnSeslendir";
            btnSeslendir.Size = new Size(75, 23);
            btnSeslendir.TabIndex = 2;
            btnSeslendir.Text = "Başlat";
            btnSeslendir.UseVisualStyleBackColor = true;
            // 
            // txtOkunacakMetin
            // 
            txtOkunacakMetin.Location = new Point(17, 58);
            txtOkunacakMetin.Name = "txtOkunacakMetin";
            txtOkunacakMetin.Size = new Size(373, 107);
            txtOkunacakMetin.TabIndex = 1;
            txtOkunacakMetin.Text = "";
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
            // grpKonusmaTani
            // 
            grpKonusmaTani.Controls.Add(lblMikrofonDurumu);
            grpKonusmaTani.Controls.Add(btnKonusmaTemizle);
            grpKonusmaTani.Controls.Add(btnDinlemeyiDurdur);
            grpKonusmaTani.Controls.Add(btnDinlemeyiBaslat);
            grpKonusmaTani.Controls.Add(txtTaninmisMetin);
            grpKonusmaTani.Controls.Add(lblKonusma);
            grpKonusmaTani.Location = new Point(461, 39);
            grpKonusmaTani.Name = "grpKonusmaTani";
            grpKonusmaTani.Size = new Size(327, 298);
            grpKonusmaTani.TabIndex = 1;
            grpKonusmaTani.TabStop = false;
            grpKonusmaTani.Text = "Konuşmayı Sese Dönüştür";
            // 
            // lblMikrofonDurumu
            // 
            lblMikrofonDurumu.AutoSize = true;
            lblMikrofonDurumu.Location = new Point(18, 245);
            lblMikrofonDurumu.Name = "lblMikrofonDurumu";
            lblMikrofonDurumu.Size = new Size(113, 15);
            lblMikrofonDurumu.TabIndex = 5;
            lblMikrofonDurumu.Text = "Mikrofon hazır değil";
            // 
            // btnKonusmaTemizle
            // 
            btnKonusmaTemizle.Location = new Point(9, 200);
            btnKonusmaTemizle.Name = "btnKonusmaTemizle";
            btnKonusmaTemizle.Size = new Size(86, 23);
            btnKonusmaTemizle.TabIndex = 4;
            btnKonusmaTemizle.Text = "Temizle";
            btnKonusmaTemizle.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeyiDurdur
            // 
            btnDinlemeyiDurdur.Location = new Point(176, 150);
            btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            btnDinlemeyiDurdur.Size = new Size(120, 23);
            btnDinlemeyiDurdur.TabIndex = 3;
            btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeyiBaslat
            // 
            btnDinlemeyiBaslat.Location = new Point(9, 150);
            btnDinlemeyiBaslat.Name = "btnDinlemeyiBaslat";
            btnDinlemeyiBaslat.Size = new Size(123, 23);
            btnDinlemeyiBaslat.TabIndex = 2;
            btnDinlemeyiBaslat.Text = "Dinlemeyi Başlat";
            btnDinlemeyiBaslat.UseVisualStyleBackColor = true;
            // 
            // txtTaninmisMetin
            // 
            txtTaninmisMetin.Location = new Point(8, 48);
            txtTaninmisMetin.Name = "txtTaninmisMetin";
            txtTaninmisMetin.Size = new Size(298, 87);
            txtTaninmisMetin.TabIndex = 1;
            txtTaninmisMetin.Text = "";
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
            // lblGenelDurum
            // 
            lblGenelDurum.AutoSize = true;
            lblGenelDurum.Location = new Point(258, 370);
            lblGenelDurum.Name = "lblGenelDurum";
            lblGenelDurum.Size = new Size(92, 15);
            lblGenelDurum.TabIndex = 2;
            lblGenelDurum.Text = "Uygulama hazır.";
            // 
            // trackBarHiz
            // 
            trackBarHiz.Location = new Point(91, 400);
            trackBarHiz.Minimum = -10;
            trackBarHiz.Name = "trackBarHiz";
            trackBarHiz.Size = new Size(104, 45);
            trackBarHiz.TabIndex = 3;
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(41, 406);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(36, 15);
            lblHiz.TabIndex = 4;
            lblHiz.Text = "Hız: 0";
            // 
            // cmbSesler
            // 
            cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSesler.FormattingEnabled = true;
            cmbSesler.Location = new Point(386, 406);
            cmbSesler.Name = "cmbSesler";
            cmbSesler.Size = new Size(121, 23);
            cmbSesler.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(544, 406);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet (.txt)";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(cmbSesler);
            Controls.Add(lblHiz);
            Controls.Add(trackBarHiz);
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
            ((System.ComponentModel.ISupportInitialize)trackBarHiz).EndInit();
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
        private TrackBar trackBarHiz;
        private Label lblHiz;
        private ComboBox cmbSesler;
        private Button btnKaydet;
    }
}
