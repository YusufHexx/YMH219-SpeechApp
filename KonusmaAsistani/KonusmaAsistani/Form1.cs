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

            btnSeslendir.Click += btnSeslendir_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;

            btnDinlemeyiBaslat.Click += btnDinlemeyiBaslat_Click;
            btnDinlemeyiDurdur.Click += btnDinlemeyiDurdur_Click;
            btnKonusmaTemizle.Click += btnKonusmaTemizle_Click;


            seslendirme.SeslendirmeBitti += () =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(() =>
                {
                    lblSesDurumu.Text = "Hazır";
                    btnDuraklat.Text = "Duraklat";
                    lblGenelDurum.Text = "Seslendirme tamamlandı.";
                }));
            };

            this.FormClosing += Form1_FormClosing;
        }

        // Metni yazıya dönüştürüyoruz

        private void btnSeslendir_Click(object sender, EventArgs e)
        {
            try
            {
                string metin = txtOkunacakMetin.Text;

                seslendirme.Seslendir(metin);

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
            }
            else
            {
                seslendirme.Duraklat();
                btnDuraklat.Text = "Devam Et";
                lblSesDurumu.Text = "Duraklatıldı.";
            }
        }
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            seslendirme.Durdur();

            lblSesDurumu.Text = "Durduruldu.";
            lblGenelDurum.Text = "Seslendirme durduruldu.";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            seslendirme.Durdur();

            txtOkunacakMetin.Clear();

            lblSesDurumu.Text = "Hazır";
            lblGenelDurum.Text = "Metin alanı temizlendi.";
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

                lblMikrofonDurumu.Text = "Dinleniyor...";
                lblGenelDurum.Text = "Mikrofon aktif.";
            }
            catch (Exception hata)
            {
                MessageBox.Show( "Konuşma tanıma başlatılamadı.\n\n" + hata.Message, "Mikrofon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error );

                lblMikrofonDurumu.Text = "Mikrofon kullanılamıyor.";
                lblGenelDurum.Text = "Konuşma tanıma başlatılamadı.";
            }
        }

        // Konuşma tanıma sonucunu alıyoruz
        private void Konusma_MetinTanitildi(string metin)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() =>
                    {
                        MetniEkranaYaz(metin);
                    }));
                }
                catch (InvalidOperationException)
                {
                    // Form kapanırsa güncelleme yapmasın
                }
            }
            else
            {
                MetniEkranaYaz(metin);
            }
        }

        private void MetniEkranaYaz(string metin)
        {
            string zaman = DateTime.Now.ToString("HH:mm:ss");

            txtTaninmisMetin.AppendText("[" + zaman + "] " + metin + Environment.NewLine
            );

            lblGenelDurum.Text = "Konuşma metne dönüştürüldü.";
        }

        private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                if (konusma != null)
                {
                    konusma.DinlemeyiDurdur();
                }

                lblMikrofonDurumu.Text = "Dinleme durduruldu.";
                lblGenelDurum.Text = "Konuşma tanıma durduruldu.";
            }
            catch (Exception hata)
            {
                MessageBox.Show( hata.Message, "Durdurma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
