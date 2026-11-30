using System.Text;

namespace KonusmaAsistani
{
    public partial class Form1 : Form
    {
        private SeslendirmeYoneticisi seslendirme;
        private KonusmaTaniyici konusma;

        public Form1()
        {
            InitializeComponent();

            seslendirme = new SeslendirmeYoneticisi();
            seslendirme.SeslendirmeBitti += Seslendirme_Bitti;

            btnSeslendir.Click += btnSeslendir_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;

            btnDinlemeyiBaslat.Click += btnDinlemeyiBaslat_Click;
            btnDinlemeyiDurdur.Click += btnDinlemeyiDurdur_Click;
            btnKonusmaTemizle.Click += btnKonusmaTemizle_Click;

            btnKaydet.Click += btnKaydet_Click;
            trackBarHiz.Scroll += trackBarHiz_Scroll;
            cmbSesler.SelectedIndexChanged += cmbSesler_SelectedIndexChanged;


            this.FormClosing += Form1_FormClosing;

            SesleriDoldur();
            ButonDurumlariniGuncelle(false);
        }

        private void ButonDurumlariniGuncelle(bool dinliyor)
        {
            btnDinlemeyiBaslat.Enabled = !dinliyor;
            btnDinlemeyiDurdur.Enabled = dinliyor;
        }

        private void SesleriDoldur()
        {
            try
            {
                var sesler = seslendirme.SesleriGetir();
                cmbSesler.Items.Clear();

                foreach (string ses in sesler)
                    cmbSesler.Items.Add(ses);

                // Türkçe ses varsa onu seç
                int turkce = sesler.FindIndex(s => s.Contains("Tolga") || s.Contains("Turk") || s.Contains("Filiz"));

                if (turkce >= 0)
                    cmbSesler.SelectedIndex = turkce;
                else if (cmbSesler.Items.Count > 0)
                    cmbSesler.SelectedIndex = 0;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sesler listelenemedi.\n\n" + hata.Message, "Ses Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        // Metni sese dönüştürüyoruz

        private void btnSeslendir_Click(object sender, EventArgs e)
        {
            try
            {
                string metin = txtOkunacakMetin.Text;

                seslendirme.Seslendir(metin);

                btnDuraklat.Text = "Duraklat";
                lblSesDurumu.Text = "Seslendiriliyor...";
                lblGenelDurum.Text = "Metin seslendiriliyor.";
            }
            catch (Exception hata)
            {
                MessageBox.Show( hata.Message, "Seslendirme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            if (seslendirme.DuraklatildiMi)
            {
                seslendirme.DevamEt();
                btnDuraklat.Text = "Duraklat";
                lblSesDurumu.Text = "Seslendiriliyor...";
                lblGenelDurum.Text = "Seslendirme devam ediyor.";
            }
            else if (lblSesDurumu.Text == "Seslendiriliyor...")
            {
                seslendirme.Duraklat();
                btnDuraklat.Text = "Devam Et";
                lblSesDurumu.Text = "Duraklatıldı.";
                lblGenelDurum.Text = "Seslendirme duraklatıldı.";
            }
        }
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            seslendirme.Durdur();

            btnDuraklat.Text = "Duraklat";
            lblSesDurumu.Text = "Durduruldu.";
            lblGenelDurum.Text = "Seslendirme durduruldu.";

        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            seslendirme.Durdur();

            txtOkunacakMetin.Clear();

            btnDuraklat.Text = "Duraklat";
            lblSesDurumu.Text = "Hazır";
            lblGenelDurum.Text = "Metin alanı temizlendi.";
        }


        private void Seslendirme_Bitti()
        {
            if (IsDisposed || !IsHandleCreated) return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    btnDuraklat.Text = "Duraklat";
                    lblSesDurumu.Text = "Hazır";
                    lblGenelDurum.Text = "Seslendirme tamamlandı.";
                }));
            }
            catch (InvalidOperationException) { }
        }


        // Konuşmayı yazıya dönüştürdüğümüz kısım

        private void btnDinlemeyiBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                // Tanıyıcıyı daha önce oluşturmadıysak oluştursun
                if (konusma == null)
                {
                    konusma = new KonusmaTaniyici();

                    konusma.MetinTanitildi += Konusma_MetinTanitildi;
                }

                konusma.DinlemeyiBaslat();

                ButonDurumlariniGuncelle(true);
                lblMikrofonDurumu.Text = "Dinleniyor...";
                lblGenelDurum.Text = "Mikrofon aktif. Tanıma dili: " + konusma.DilAdi;
            }
            catch (Exception hata)
            {
                MessageBox.Show( "Konuşma tanıma başlatılamadı.\n\n" + hata.Message, "Mikrofon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error );
                
                ButonDurumlariniGuncelle(false);
                lblMikrofonDurumu.Text = "Mikrofon kullanılamıyor.";
                lblGenelDurum.Text = "Konuşma tanıma başlatılamadı.";
            }
        }

        private void cmbSesler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSesler.SelectedItem != null)
                seslendirme.SesSec(cmbSesler.SelectedItem.ToString());
        }

        private void trackBarHiz_Scroll(object sender, EventArgs e)
        {
            seslendirme.Hiz = trackBarHiz.Value;
            lblHiz.Text = "Hız: " + trackBarHiz.Value;
        }

        // Tanınan metni .txt dosyasına kaydettiğimiz kısım
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaninmisMetin.Text))
            {
                MessageBox.Show("Kaydedilecek bir metin yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = "taninan_metin_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(dialog.FileName, txtTaninmisMetin.Text, Encoding.UTF8);
                    lblGenelDurum.Text = "Metin dosyaya kaydedildi.";
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Dosya kaydedilemedi.\n\n" + hata.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Konuşma tanıma sonucunu alıyoruz
        private void Konusma_MetinTanitildi(string metin)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

                try
                {
                    if (InvokeRequired)
                        BeginInvoke(new Action(() => MetniEkranaYaz(metin)));
                    else
                        MetniEkranaYaz(metin);
                }
                catch (InvalidOperationException)
                {
                    // Form kapanırsa güncelleme yapmasın
                }   
            
        }

        private void MetniEkranaYaz(string metin)
        {
            string zaman = DateTime.Now.ToString("HH:mm:ss");

            txtTaninmisMetin.AppendText("[" + zaman + "] " + metin + Environment.NewLine);

            lblGenelDurum.Text = "Konuşma metne dönüştürüldü.";
        }

        private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                konusma?.DinlemeyiDurdur();

                ButonDurumlariniGuncelle(false);
                lblMikrofonDurumu.Text = "Dinleme durduruldu.";
                lblGenelDurum.Text = "Konuşma tanıma durduruldu.";
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Durdurma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKonusmaTemizle_Click(object sender, EventArgs e)
        {
            txtTaninmisMetin.Clear();

            lblGenelDurum.Text = "Tanınan metinler temizlendi.";
        }

        // Form kapandığında temizleme
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            seslendirme?.Temizle();
            konusma?.Temizle();
        }
    }
}
