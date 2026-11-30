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
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            pnlDurum = new Panel();
            lblGenelDurum = new Label();
            grpMetinSes = new GroupBox();
            lblMetin = new Label();
            lblSesDurumu = new Label();
            txtOkunacakMetin = new RichTextBox();
            btnSeslendir = new Button();
            btnDuraklat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            lblSesBaslik = new Label();
            cmbSesler = new ComboBox();
            lblHiz = new Label();
            trackBarHiz = new TrackBar();
            grpKonusmaTani = new GroupBox();
            lblKonusma = new Label();
            lblMikrofonDurumu = new Label();
            txtTaninmisMetin = new RichTextBox();
            btnDinlemeyiBaslat = new Button();
            btnDinlemeyiDurdur = new Button();
            btnKonusmaTemizle = new Button();
            btnKaydet = new Button();
            pnlBaslik.SuspendLayout();
            pnlDurum.SuspendLayout();
            grpMetinSes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarHiz).BeginInit();
            grpKonusmaTani.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.BackColor = Color.FromArgb(30, 41, 59);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(860, 62);
            pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 8);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(260, 28);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sesli Metin Uygulaması";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.BackColor = Color.Transparent;
            lblAltBaslik.Font = new Font("Segoe UI", 9F);
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(22, 37);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(200, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Text-to-Speech  ·  Speech-to-Text";
            // 
            // pnlDurum
            // 
            pnlDurum.BackColor = Color.FromArgb(226, 232, 240);
            pnlDurum.Controls.Add(lblGenelDurum);
            pnlDurum.Dock = DockStyle.Bottom;
            pnlDurum.Location = new Point(0, 528);
            pnlDurum.Name = "pnlDurum";
            pnlDurum.Size = new Size(860, 32);
            pnlDurum.TabIndex = 3;
            // 
            // lblGenelDurum
            // 
            lblGenelDurum.AutoSize = true;
            lblGenelDurum.BackColor = Color.Transparent;
            lblGenelDurum.Font = new Font("Segoe UI", 9F);
            lblGenelDurum.ForeColor = Color.FromArgb(51, 65, 85);
            lblGenelDurum.Location = new Point(20, 8);
            lblGenelDurum.Name = "lblGenelDurum";
            lblGenelDurum.Size = new Size(92, 15);
            lblGenelDurum.TabIndex = 0;
            lblGenelDurum.Text = "Uygulama hazır.";
            // 
            // grpMetinSes
            // 
            grpMetinSes.BackColor = Color.White;
            grpMetinSes.Controls.Add(lblMetin);
            grpMetinSes.Controls.Add(lblSesDurumu);
            grpMetinSes.Controls.Add(txtOkunacakMetin);
            grpMetinSes.Controls.Add(btnSeslendir);
            grpMetinSes.Controls.Add(btnDuraklat);
            grpMetinSes.Controls.Add(btnDurdur);
            grpMetinSes.Controls.Add(btnTemizle);
            grpMetinSes.Controls.Add(lblSesBaslik);
            grpMetinSes.Controls.Add(cmbSesler);
            grpMetinSes.Controls.Add(lblHiz);
            grpMetinSes.Controls.Add(trackBarHiz);
            grpMetinSes.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpMetinSes.ForeColor = Color.FromArgb(30, 41, 59);
            grpMetinSes.Location = new Point(20, 78);
            grpMetinSes.Name = "grpMetinSes";
            grpMetinSes.Size = new Size(410, 430);
            grpMetinSes.TabIndex = 1;
            grpMetinSes.TabStop = false;
            grpMetinSes.Text = "Metni Sese Dönüştür";
            // 
            // lblMetin
            // 
            lblMetin.AutoSize = true;
            lblMetin.Font = new Font("Segoe UI", 9F);
            lblMetin.ForeColor = Color.FromArgb(71, 85, 105);
            lblMetin.Location = new Point(16, 32);
            lblMetin.Name = "lblMetin";
            lblMetin.Size = new Size(97, 15);
            lblMetin.TabIndex = 0;
            lblMetin.Text = "Okunacak Metin:";
            // 
            // lblSesDurumu
            // 
            lblSesDurumu.AutoSize = false;
            lblSesDurumu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSesDurumu.ForeColor = Color.FromArgb(37, 99, 235);
            lblSesDurumu.Location = new Point(224, 32);
            lblSesDurumu.Name = "lblSesDurumu";
            lblSesDurumu.Size = new Size(170, 18);
            lblSesDurumu.TabIndex = 1;
            lblSesDurumu.Text = "Hazır";
            lblSesDurumu.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtOkunacakMetin
            // 
            txtOkunacakMetin.BackColor = Color.FromArgb(248, 250, 252);
            txtOkunacakMetin.BorderStyle = BorderStyle.FixedSingle;
            txtOkunacakMetin.Font = new Font("Segoe UI", 10.5F);
            txtOkunacakMetin.ForeColor = Color.FromArgb(15, 23, 42);
            txtOkunacakMetin.Location = new Point(16, 56);
            txtOkunacakMetin.Name = "txtOkunacakMetin";
            txtOkunacakMetin.Size = new Size(378, 120);
            txtOkunacakMetin.TabIndex = 2;
            txtOkunacakMetin.Text = "";
            // 
            // btnSeslendir
            // 
            btnSeslendir.BackColor = Color.FromArgb(22, 163, 74);
            btnSeslendir.Cursor = Cursors.Hand;
            btnSeslendir.FlatAppearance.BorderSize = 0;
            btnSeslendir.FlatStyle = FlatStyle.Flat;
            btnSeslendir.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSeslendir.ForeColor = Color.White;
            btnSeslendir.Location = new Point(16, 190);
            btnSeslendir.Name = "btnSeslendir";
            btnSeslendir.Size = new Size(118, 36);
            btnSeslendir.TabIndex = 3;
            btnSeslendir.Text = "Başlat";
            btnSeslendir.UseVisualStyleBackColor = false;
            // 
            // btnDuraklat
            // 
            btnDuraklat.BackColor = Color.FromArgb(217, 119, 6);
            btnDuraklat.Cursor = Cursors.Hand;
            btnDuraklat.FlatAppearance.BorderSize = 0;
            btnDuraklat.FlatStyle = FlatStyle.Flat;
            btnDuraklat.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDuraklat.ForeColor = Color.White;
            btnDuraklat.Location = new Point(146, 190);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(118, 36);
            btnDuraklat.TabIndex = 4;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = false;
            // 
            // btnDurdur
            // 
            btnDurdur.BackColor = Color.FromArgb(220, 38, 38);
            btnDurdur.Cursor = Cursors.Hand;
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.FlatStyle = FlatStyle.Flat;
            btnDurdur.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDurdur.ForeColor = Color.White;
            btnDurdur.Location = new Point(276, 190);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(118, 36);
            btnDurdur.TabIndex = 5;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(16, 236);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(378, 32);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // lblSesBaslik
            // 
            lblSesBaslik.AutoSize = true;
            lblSesBaslik.Font = new Font("Segoe UI", 9F);
            lblSesBaslik.ForeColor = Color.FromArgb(71, 85, 105);
            lblSesBaslik.Location = new Point(16, 284);
            lblSesBaslik.Name = "lblSesBaslik";
            lblSesBaslik.Size = new Size(26, 15);
            lblSesBaslik.TabIndex = 7;
            lblSesBaslik.Text = "Ses:";
            // 
            // cmbSesler
            // 
            cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSesler.FlatStyle = FlatStyle.Flat;
            cmbSesler.Font = new Font("Segoe UI", 9.5F);
            cmbSesler.FormattingEnabled = true;
            cmbSesler.Location = new Point(16, 304);
            cmbSesler.Name = "cmbSesler";
            cmbSesler.Size = new Size(378, 25);
            cmbSesler.TabIndex = 8;
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.Font = new Font("Segoe UI", 9F);
            lblHiz.ForeColor = Color.FromArgb(71, 85, 105);
            lblHiz.Location = new Point(16, 346);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(36, 15);
            lblHiz.TabIndex = 9;
            lblHiz.Text = "Hız: 0";
            // 
            // trackBarHiz
            // 
            trackBarHiz.LargeChange = 2;
            trackBarHiz.Location = new Point(16, 366);
            trackBarHiz.Maximum = 10;
            trackBarHiz.Minimum = -10;
            trackBarHiz.Name = "trackBarHiz";
            trackBarHiz.Size = new Size(378, 45);
            trackBarHiz.TabIndex = 10;
            trackBarHiz.TickFrequency = 2;
            // 
            // grpKonusmaTani
            // 
            grpKonusmaTani.BackColor = Color.White;
            grpKonusmaTani.Controls.Add(lblKonusma);
            grpKonusmaTani.Controls.Add(lblMikrofonDurumu);
            grpKonusmaTani.Controls.Add(txtTaninmisMetin);
            grpKonusmaTani.Controls.Add(btnDinlemeyiBaslat);
            grpKonusmaTani.Controls.Add(btnDinlemeyiDurdur);
            grpKonusmaTani.Controls.Add(btnKonusmaTemizle);
            grpKonusmaTani.Controls.Add(btnKaydet);
            grpKonusmaTani.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpKonusmaTani.ForeColor = Color.FromArgb(30, 41, 59);
            grpKonusmaTani.Location = new Point(445, 78);
            grpKonusmaTani.Name = "grpKonusmaTani";
            grpKonusmaTani.Size = new Size(395, 430);
            grpKonusmaTani.TabIndex = 2;
            grpKonusmaTani.TabStop = false;
            grpKonusmaTani.Text = "Konuşmayı Metne Dönüştür";
            // 
            // lblKonusma
            // 
            lblKonusma.AutoSize = true;
            lblKonusma.Font = new Font("Segoe UI", 9F);
            lblKonusma.ForeColor = Color.FromArgb(71, 85, 105);
            lblKonusma.Location = new Point(16, 32);
            lblKonusma.Name = "lblKonusma";
            lblKonusma.Size = new Size(104, 15);
            lblKonusma.TabIndex = 0;
            lblKonusma.Text = "Tanınan Konuşma:";
            // 
            // lblMikrofonDurumu
            // 
            lblMikrofonDurumu.AutoSize = false;
            lblMikrofonDurumu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblMikrofonDurumu.ForeColor = Color.FromArgb(220, 38, 38);
            lblMikrofonDurumu.Location = new Point(190, 32);
            lblMikrofonDurumu.Name = "lblMikrofonDurumu";
            lblMikrofonDurumu.Size = new Size(189, 18);
            lblMikrofonDurumu.TabIndex = 1;
            lblMikrofonDurumu.Text = "Mikrofon hazır değil";
            lblMikrofonDurumu.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTaninmisMetin
            // 
            txtTaninmisMetin.BackColor = Color.FromArgb(248, 250, 252);
            txtTaninmisMetin.BorderStyle = BorderStyle.FixedSingle;
            txtTaninmisMetin.Font = new Font("Segoe UI", 10.5F);
            txtTaninmisMetin.ForeColor = Color.FromArgb(15, 23, 42);
            txtTaninmisMetin.Location = new Point(16, 56);
            txtTaninmisMetin.Name = "txtTaninmisMetin";
            txtTaninmisMetin.ReadOnly = true;
            txtTaninmisMetin.Size = new Size(363, 250);
            txtTaninmisMetin.TabIndex = 2;
            txtTaninmisMetin.Text = "";
            // 
            // btnDinlemeyiBaslat
            // 
            btnDinlemeyiBaslat.BackColor = Color.FromArgb(22, 163, 74);
            btnDinlemeyiBaslat.Cursor = Cursors.Hand;
            btnDinlemeyiBaslat.FlatAppearance.BorderSize = 0;
            btnDinlemeyiBaslat.FlatStyle = FlatStyle.Flat;
            btnDinlemeyiBaslat.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDinlemeyiBaslat.ForeColor = Color.White;
            btnDinlemeyiBaslat.Location = new Point(16, 320);
            btnDinlemeyiBaslat.Name = "btnDinlemeyiBaslat";
            btnDinlemeyiBaslat.Size = new Size(175, 38);
            btnDinlemeyiBaslat.TabIndex = 3;
            btnDinlemeyiBaslat.Text = "Dinlemeyi Başlat";
            btnDinlemeyiBaslat.UseVisualStyleBackColor = false;
            // 
            // btnDinlemeyiDurdur
            // 
            btnDinlemeyiDurdur.BackColor = Color.FromArgb(220, 38, 38);
            btnDinlemeyiDurdur.Cursor = Cursors.Hand;
            btnDinlemeyiDurdur.FlatAppearance.BorderSize = 0;
            btnDinlemeyiDurdur.FlatStyle = FlatStyle.Flat;
            btnDinlemeyiDurdur.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDinlemeyiDurdur.ForeColor = Color.White;
            btnDinlemeyiDurdur.Location = new Point(204, 320);
            btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            btnDinlemeyiDurdur.Size = new Size(175, 38);
            btnDinlemeyiDurdur.TabIndex = 4;
            btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            btnDinlemeyiDurdur.UseVisualStyleBackColor = false;
            // 
            // btnKonusmaTemizle
            // 
            btnKonusmaTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnKonusmaTemizle.Cursor = Cursors.Hand;
            btnKonusmaTemizle.FlatAppearance.BorderSize = 0;
            btnKonusmaTemizle.FlatStyle = FlatStyle.Flat;
            btnKonusmaTemizle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnKonusmaTemizle.ForeColor = Color.White;
            btnKonusmaTemizle.Location = new Point(16, 370);
            btnKonusmaTemizle.Name = "btnKonusmaTemizle";
            btnKonusmaTemizle.Size = new Size(175, 34);
            btnKonusmaTemizle.TabIndex = 5;
            btnKonusmaTemizle.Text = "Temizle";
            btnKonusmaTemizle.UseVisualStyleBackColor = false;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(204, 370);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(175, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet (.txt)";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(860, 560);
            Controls.Add(grpKonusmaTani);
            Controls.Add(grpMetinSes);
            Controls.Add(pnlDurum);
            Controls.Add(pnlBaslik);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Sesli Metin Uygulaması";
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            pnlDurum.ResumeLayout(false);
            pnlDurum.PerformLayout();
            grpMetinSes.ResumeLayout(false);
            grpMetinSes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarHiz).EndInit();
            grpKonusmaTani.ResumeLayout(false);
            grpKonusmaTani.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlDurum;
        private Label lblSesBaslik;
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