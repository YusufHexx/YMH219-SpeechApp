using System;
using System.Collections.Generic;
using System.Text;
using System.Speech.Synthesis;

namespace KonusmaAsistani
{
    //Metni sese dönüştürüyoruz, seslendirmeyi başlat,duraklat ve durdurma
    internal class SeslendirmeYoneticisi
    {
        private SpeechSynthesizer sesMotoru;
        public bool DuraklatildiMi => sesMotoru.State == SynthesizerState.Paused;
        public event Action SeslendirmeBitti;

        public SeslendirmeYoneticisi()
        {
            sesMotoru = new SpeechSynthesizer();

            sesMotoru.Rate = 0;
            sesMotoru.Volume = 100;

            //Okuma bitince  durum etiketini güncellemek için action ekledik
            sesMotoru.SpeakCompleted += (s, e) =>
            {
                if (!e.Cancelled) SeslendirmeBitti?.Invoke();
            };
        }

        // Ses hızı, +10 -10
        public int Hiz
        {
            get { return sesMotoru.Rate; }
            set { sesMotoru.Rate = Math.Max(-10, Math.Min(10, value)); }
        }

        //Ses seçimi için liste
        public List<string> SesleriGetir()
        {
            return sesMotoru.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name).ToList();
        }

        public void SesSec(string ad)
        {
            sesMotoru.SelectVoice(ad);
        }

        //Metni seslendir
        public void Seslendir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen okunacak bir metin girin.");

            if (DuraklatildiMi) sesMotoru.Resume();   // duraklıysa önce devam ettirsin 
            sesMotoru.SpeakAsyncCancelAll();
            sesMotoru.SpeakAsync(metin);
        }

        // Seslendirmeyi duraklat
        public void Duraklat()
        {
            if (sesMotoru.State == SynthesizerState.Speaking)
            {
                sesMotoru.Pause();
            }
        }

        // Seslendirmeye devam
        public void DevamEt()
        {
            if (sesMotoru.State == SynthesizerState.Paused)
            {
                sesMotoru.Resume();
            }
        }

        // Seslendirmeyi durdur
        public void Durdur()
        {
            if (DuraklatildiMi) sesMotoru.Resume();
            sesMotoru.SpeakAsyncCancelAll();
        }

        // Kaynakları serbest bırak, arka planı temizle
        public void Temizle()
        {
            sesMotoru.SpeakAsyncCancelAll();
            sesMotoru.Dispose();
        }
    }
}
