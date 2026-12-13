# YMH219-Translator

Çok Dilli Sözlük ve Çeviri Uygulaması. Kullanıcının yazdığı metni, seçilen kaynak dilden hedef dile bir web servisi (API) üzerinden çeviren Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler
- C# / .NET, Windows Forms
- HttpClient (web API çağrısı)
- async / await (arayüzü dondurmadan çalışma)
- System.Text.Json (JSON çözümleme)
- Çeviri servisi: MyMemory (ücretsiz, API anahtarı gerektirmez)

Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/KULLANICI_ADIN/YMH219-Translator.git`
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. F5 ile çalıştırın.
4. Uygulama internet bağlantısı gerektirir.

## Temel Özellikler
- Kaynak ve hedef dil seçimi (tr, en, de, fr, es, it)
- Metni asenkron olarak API'ye gönderme, istek sürerken arayüz donmaz
- Çeviriyi ekranda gösterme
- Çeviri işlemi ayrı bir servis sınıfında (`CeviriServisi`) yazılmıştır
- Hata yönetimi: internet yoksa, servise ulaşılamazsa veya zaman aşımı olursa kullanıcıya mesaj gösterilir, uygulama kapanmaz
- Boş metin ve aynı dil seçimi için uyarı verilir

## Ekran Görüntüleri
![Başarılı çeviri](screenshots/ekran1.png)
![İnternet yokken hata mesajı](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- MyMemory ücretsiz bir servistir, günlük kullanım sınırı vardır ve tek kelimelik çevirilerde bazen kalitesiz sonuç dönebilir.
- Dil listesi sabittir, yeni diller koda eklenerek genişletilebilir.
- Çeviri geçmişi ve sesli okuma gibi isteğe bağlı özellikler eklenmemiştir.

## Öğrenci
Sıla Akdemir - 260541319