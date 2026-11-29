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

        public SeslendirmeYoneticisi()
        {
            sesMotoru = new SpeechSynthesizer();

            sesMotoru.Rate = 0;
            sesMotoru.Volume = 100;
        }

        //Metni seslendir
        public void Seslendir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) throw new ArgumentException("Lütfen okunacak bir metin girin.");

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
