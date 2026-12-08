# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen, kullanıcının girdiği metni seçilen kaynak dilden hedef dile asenkron olarak çeviren C# Windows Forms uygulaması.

**Öğrenci:** Büşra Yeşilbulut  
**Öğrenci No:** 240541094

## Kullanılan Teknolojiler ve API
* C# / .NET Windows Forms
* `HttpClient` ve `async/await` asenkron programlama yapısı
* `System.Text.Json` (JSON yanıt çözümleme)
* **Çeviri Servisi:** Ücretsiz ve API anahtarı gerektirmeyen **MyMemory Translation API**

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayara klonlayın veya `<> Code -> Download ZIP` ile indirin.
2. `YMH219-Translator.sln` (veya `.csproj`) dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak uygulamayı derleyip çalıştırın.

## Uygulamanın Temel Özellikleri
* 8 farklı dil arasında kaynak ve hedef dil seçimi
* Arayüzü dondurmadan (`async/await`) çalışan asenkron API isteği
* Çeviri işlemlerinin ayrı bir `CeviriServisi` sınıfında kapsüllenmesi
* İnternet kesintisi veya zaman aşımı durumlarında çökmeden kullanıcıya anlaşılır hata mesajı gösterimi

## Ekran Görüntüleri
### Başarılı Çeviri İşlemi
![Başarılı Çeviri](ceviri-basarili.png)

### Ağ / Zaman Aşımı Hata Yönetimi
![Hata Yönetimi](hata-yonetimi.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Uygulama çeviri işlemi için aktif internet bağlantısı gerektirir.
* Ücretsiz MyMemory API günlük karakter/istek limitine tabidir.
* İlerleyen sürümlerde çeviri geçmişi ve sesli okuma özelliği eklenebilir.
