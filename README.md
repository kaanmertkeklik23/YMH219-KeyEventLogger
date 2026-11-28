# YMH219-KeyEventLogger — Eğitsel Klavye Olay Kaydedici (Key Event Logger)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında Windows Forms klavye olaylarının (`KeyDown`, `KeyUp`) nasıl yakalandığını, zaman damgasıyla nasıl modellendiğini ve dosya akışlarıyla (`StreamWriter`) `.txt` formatında nasıl dışa aktarıldığını gösteren **eğitsel** bir masaüstü uygulamasıdır.

> **Kapsam ve Güvenlik Sınırı:** Bu uygulama gerçek bir sistem keylogger'ı değildir. Yalnızca kendi uygulama penceresi odaktayken (`KeyPreview = true`) yapılan tuş girişlerini yakalar. Global keyboard hook, arka plan gizli çalışması veya ağ üzerinden veri gönderimi kesinlikle içermez.

## Kullanılan Teknolojiler ve Kütüphaneler

- **Dil & Platform:** C# 12 · .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Kütüphaneler:** `System.IO` (`StreamWriter`), `System.Linq` (İstatistik ve tarih/tuş filtreleme), `System.Collections.Generic` (`List<TusOlayKaydi>`)

## Kurulum ve Çalıştırma Adımları

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/kaanmertkeklik23/YMH219-KeyEventLogger.git
   cd YMH219-KeyEventLogger
   ```
2. Uygulamayı derleyin ve çalıştırın:
   ```bash
   dotnet run
   ```

## Uygulamanın Temel Özellikleri

- **Klavye Olay Yakalama (`KeyDown` / `KeyUp`):** Uygulama penceresi aktifken basılan ve bırakılan tuşların adı (`KeyCode`), sanal tuş kodu (`KeyValue`), modifikatör tuş bilgisi (`Shift`, `Ctrl`, `Alt`) ve milisaniye hassasiyetli zaman damgası (`HH:mm:ss.fff`) anlık olarak listelenir.
- **Kayıt Kontrolü ve Görsel Durum Göstergesi:** `Kaydı Başlat`, `Kaydı Durdur` ve `Kayıtları Temizle` butonlarıyla kayıt akışı yönetilir; aktif/pasif durumu renkli gösterge panelinde açıkça belirtilir.
- **İstatistik ve Frekans Analizi:** Toplam yakalanan olay sayısı, toplam tuş basımı (`KeyDown`) ve en sık kullanılan tuşların kullanım sayıları canlı olarak hesaplanır.
- **Saat Aralığı ve Tuş Filtreleme:** Kayıtlar başlangıç-bitiş saat aralığına veya aranan tuş adına göre anlık filtrelenebilir.
- **`.TXT` Raporu Olarak Kaydetme:** Yakalanan tüm olaylar ve en sık kullanılan tuş istatistikleri `StreamWriter` ile `.txt` dosyasına kaydedilir.

## Ekran Görüntüleri

### 1. Kayıt Aktifken Yakalanan Tuş Olayları ve İstatistik Paneli
![Kayıt Aktif Görünümü](screenshots/ekran1.png)

### 2. Kayıt Durdurulduğunda Tuş/Zaman Filtreleme Görünümü
![Filtreleme Görünümü](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Güvenlik kuralları gereği yalnızca form penceresi aktifken tuş olaylarını dinler.

## Öğrenci Bilgileri

- **Ad Soyad:** Kaan Mert KEKLİK
- **Öğrenci Numarası:** 250541053
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
