using System;
using System.Collections.Generic;
using System.Speech.Recognition;
using System.Text;

namespace KonusmaAsistani
{
    internal class KonusmaTaniyici
    {
        private SpeechRecognitionEngine taniyici;
        public bool Dinliyor { get; private set; }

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
            if (Dinliyor) return;
            taniyici.RecognizeAsync(RecognizeMode.Multiple);
            Dinliyor = true;
        }


        public void DinlemeyiDurdur()
        {
            if (!Dinliyor) return;
            taniyici.RecognizeAsyncStop();
            Dinliyor = false;
        }

        //Arka planı temizleme
        public void Temizle()
        {
            taniyici.RecognizeAsyncCancel();
            taniyici.Dispose();
        }
    }
}
