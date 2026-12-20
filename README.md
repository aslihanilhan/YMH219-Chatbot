# YMH219 - LLM Sohbet Botu (Ollama)

Bu proje, YMH219 dersi kapsamında C# Windows Forms (.NET 10.0) ve yerel çalışan Ollama LLM servisi kullanılarak geliştirilmiş bir masaüstü sohbet uygulamasıdır.

## Öğrenci Bilgileri
* **Ad Soyad:** Aslıhan İlhan
* **Öğrenci No:** 250541098

## Kullanılan Teknolojiler
* **Dil & Framework:** C#, Windows Forms (.NET 10.0)
* **Yapay Zeka Altyapısı:** Ollama (Yerel LLM)
* **Model:** `qwen2.5:3b`
* **Kütüphaneler & Yapılar:** `HttpClient`, `async/await`, `System.Text.Json`, `TableLayoutPanel`

## Özellikler
* **Ayrı Servis Mimarisi:** Sohbet ve API iletişim mantığı `ChatServisi.cs` sınıfında kapsüllenmiştir.
* **Bağlam Koruma (Hafıza):** Konuşma geçmişi liste halinde tutularak modelin önceki mesajları hatırlaması sağlanmıştır.
* **Hata Yönetimi:** Bağlantı kopması, zaman aşımı veya API hatalarına karşı `try-catch` blokları eklenmiştir.
* **Sohbeti Temizleme:** Tek tıkla konuşma geçmişini sıfırlayıp yeni bir sohbet başlatma imkânı sunar.
* **Duyarlı Arayüz:** `TableLayoutPanel` kullanılarak farklı ekran ölçeklendirmelerinde (DPI) buton ve yazı kesilmeleri önlenmiştir.

## Kurulum ve Çalıştırma
1. Bilgisayara [Ollama](https://ollama.com/) kurun.
2. Terminal/Komut İstemi üzerinden modeli indirin ve çalıştırın:
   ```bash
   ollama run qwen2.5:3b
   ```
3. Bu depoyu bilgisayarınıza klonlayın veya indirin.
4. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın ve **F5** tuşuna basarak çalıştırın.

## Ekran Görüntüleri
![Sohbet Ekranı 1](ekran-goruntusu-1.png)
![Sohbet Ekranı 2](ekran-goruntusu-2.png)

## Bilinen Sınırlamalar
* Yerel olarak çalıştırılan `qwen2.5:3b` gibi düşük parametreli (3B) modeller kullanıldığı için bazı Türkçe özel isimlerde yazım bozulmaları veya küçük halüsinasyonlar görülebilmektedir.
* Yanıt hızı, uygulamanın çalıştığı bilgisayarın işlemci (CPU) ve bellek (RAM) kapasitesine göre değişiklik gösterebilir.
* İlk mesaj gönderiminde modelin belleğe yüklenmesi nedeniyle kısa bir bekleme süresi oluşabilir.
