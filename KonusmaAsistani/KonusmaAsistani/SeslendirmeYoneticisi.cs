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
