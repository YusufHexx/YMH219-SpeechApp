# YMH219-SpeechApp

**Speech-to-Text ve Text-to-Speech Uygulaması**

Windows Forms uygulamasıdır. Uygulama iki yönlü çalışır:

- **Metni sese dönüştürme (Text-to-Speech):** Yazılan metin seçilen sesle sesli okunur.
- **Konuşmayı metne dönüştürme (Speech-to-Text):** Mikrofondan alınan konuşma metne çevrilir ve zaman damgasıyla listelenir.

## Kullanılan Teknolojiler

- Windows.Media.SpeechRecognition (Windows yerleşik API)
- C# / .NET (Windows Forms)
- Visual Studio
- NuGet paketi: `System.Speech (yalnızca TTS için)`

## Temel Özellikler

**Text-to-Speech**
- Metni okutma, duraklatma / devam ettirme, durdurma ve temizleme
- Yüklü seslerden ses seçimi (ComboBox)
- Konuşma hızı ayarı (TrackBar, -10 ile +10)
- Okuma bittiğinde durum bilgisinin otomatik güncellenmesi

**Speech-to-Text**
- Mikrofondan konuşmayı dinleme ve metne dönüştürme
- Her satırın başına saat bilgisi eklenmesi (`[HH:mm:ss]`)
- Türkçe (`tr-TR`) tanıyıcı yüklüyse otomatik kullanma, yoksa varsayılan dile geçme
- Tanınan metni `.txt` dosyasına kaydetme
- Dinleme durumuna göre Başlat / Durdur butonlarının etkinleştirilmesi

**Genel**
- Arayüzde aktif işlemin açıkça gösterilmesi (ses durumu, mikrofon durumu, alt durum çubuğu)
- Mikrofon veya ses servisine erişilemediğinde anlaşılır hata mesajları
- Form kapanırken ses ve tanıma kaynaklarının serbest bırakılması

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Form1.cs` | Arayüz olayları ve kullanıcı geri bildirimi |
| `Form1.Designer.cs` | Arayüz tasarımı |
| `SeslendirmeYoneticisi.cs` | `SpeechSynthesizer` ile metin okuma, duraklatma, ses ve hız yönetimi |
| `KonusmaTaniyici.cs` | `SpeechRecognitionEngine` ile mikrofondan konuşma tanıma |

Sınıflar arası iletişim olaylarla (`event`) sağlanır. Tanıma sonucu ve okuma bitişi arka plan thread'inde gelir, arayüze `BeginInvoke` ile aktarılır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/YusufHexx/YMH219-SpeechApp
   ```
2. `.sln` dosyasını Visual Studio ile açın.
3. NuGet paketi eksikse **Araçlar → NuGet Paket Yöneticisi → Çözüm için NuGet Paketlerini Yönet** bölümünden `System.Speech` paketini yükleyin.
4. **F5** ile uygulamayı çalıştırın.

**Gereksinimler:** Windows işletim sistemi, çalışan bir mikrofon (konuşma tanıma için) ve hoparlör / kulaklık.

## Kullanım

1. **Metni sese dönüştürmek için:** Soldaki alana metni yazın, isterseniz ses ve hızı seçin, **Başlat**'a basın. **Duraklat** butonu duraklatır, tekrar basınca devam ettirir.
2. **Konuşmayı metne dönüştürmek için:** Sağdaki **Dinlemeyi Başlat** butonuna basıp konuşun. Tanınan metin zaman damgasıyla listelenir. **Kaydet (.txt)** ile dosyaya yazdırabilirsiniz.

## Ekran Görüntüleri
NOT: Sesi metne dönüştürme de çalışıyordu fakat evdeki bilgisayarımda mikrofon olmadığından ekran görüntüsünü alamadım. Bu yüzden sesi metne dönüştürme ekran görüntüsü ve txt kaydetme ekran görüntüsü yok.

| Ana ekran | Metni sese dönüştürme | Seslendirme için ses seçme |
|---|---|
| ![Ana ekran](screenshots/ana-ekran.png) | ![Text-to-Speech](screenshots/tts.png) | ![Text-to-Speech2](screenshots/tts2.png) | ![Text-to-Speech3](screenshots/ekran-sessecenek.png) |

| Konuşmayı metne dönüştürme | Metni dosyaya kaydetme |
|---|---|
| ![Speech-to-Text](screenshots/ekran3-stt.png) | ![Kaydet](screenshots/ekran4-kaydet.png) | ![Kaydet2](screenshots/ekran4-kaydet2.png) |


## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` yalnızca **Windows**'ta çalışır.
- Türkçe konuşma tanıyıcı her bilgisayarda yüklü değildir. `tr-TR` bulunamazsa uygulama varsayılan tanıyıcıyı (genellikle `en-US`) kullanır ve kullanılan dil alt durum çubuğunda gösterilir.
- Türkçe ses yüklü değilse ses listesinde yalnızca sistemde bulunan sesler görünür.
- Hız ayarı bir sonraki seslendirmede geçerli olur, o an okunan metni etkilemez.
- Tanıma kalitesi mikrofona ve ortam gürültüsüne bağlıdır.
- Konuşma tanıma internet bağlantısı ve 'Çevrimiçi konuşma tanıma' ayarının açık olmasını gerektirir.
- Geliştirme fikirleri: ses seviyesi ayarı, tanınan metni otomatik kaydetme, farklı dil seçimi.

## Öğrenci Bilgileri
* **Adı Soyadı:** Yusuf Tilli
* **Öğrenci Numarası:** 260541301
* **Ders:** YMH 219 - Nesne Tabanlı Programlama
