using System;
using System.Collections.Generic;
using System.Speech.Recognition;
using System.Text;
using System.Linq;

namespace KonusmaAsistani
{
    internal class KonusmaTaniyici
    {
        private SpeechRecognitionEngine taniyici;
        public bool Dinliyor { get; private set; }
        public string DilAdi { get; private set; }
        //Tanıdığı metni forma iletme
        public event Action<string> MetinTanitildi;

        public KonusmaTaniyici()
        {

            // Türkçe tanıyıcı varsa onu aldık, yoksa varsayılanı
            var turkce = SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r => r.Culture.Name.Equals("tr-TR", StringComparison.OrdinalIgnoreCase));

            taniyici = turkce != null ? new SpeechRecognitionEngine(turkce) : new SpeechRecognitionEngine();

            try
            {
                taniyici.LoadGrammar(new DictationGrammar()); // Dil bilgisini yükledik
                taniyici.SetInputToDefaultAudioDevice(); //Mikrofon
                taniyici.SpeechRecognized += Taniyici_SpeechRecognized; //Konuşma algılarsa
                DilAdi = taniyici.RecognizerInfo.Culture.Name;
            }
            catch
            {
                taniyici.Dispose();
                throw;
            }

        }

        //Yüklü olan tanıma dillerini metin olarak bize versin
        public static string KurulumDilleri()
        {
            var diller = SpeechRecognitionEngine.InstalledRecognizers()
                                                .Select(r => r.Culture.Name)
                                                .ToList();
            return diller.Count > 0 ? string.Join(", ", diller) : "Yüklü tanıyıcı yok";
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
