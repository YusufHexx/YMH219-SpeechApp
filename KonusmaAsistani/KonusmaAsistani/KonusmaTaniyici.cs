using System;
using System.Collections.Generic;
using System.Speech.Recognition;
using System.Text;

namespace KonusmaAsistani
{
    internal class KonusmaTaniyici
    {
        private SpeechRecognitionEngine taniyici;

        //Tanıdığı metni forma iletme
        public event Action<string> MetinTanitildi;

        public KonusmaTaniyici()
        {
            taniyici = new SpeechRecognitionEngine();

            //Konuşmayı tanıması için dil bilgisini yüklüyoruz
            DictationGrammar dilbilgisi = new DictationGrammar();

            taniyici.LoadGrammar(dilbilgisi);

            //Mikrofon
            taniyici.SetInputToDefaultAudioDevice();

            //Konuşma algılarsa
            taniyici.SpeechRecognized += Taniyici_SpeechRecognized;
        }

        private void Taniyici_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if(e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
            {
                MetinTanitildi.Invoke(e.Result.Text);
            }
        }

        public void DinlemeyiBaslat()
        {
            taniyici.RecognizeAsync(RecognizeMode.Multiple);
        }

        public void DinlemeyiDurdur()
        {
            taniyici.RecognizeAsyncStop();
        }

        //Arka planı temizleme
        public void Temizle()
        {
            taniyici.RecognizeAsyncCancel();
            taniyici.Dispose();
        }
    }
}
