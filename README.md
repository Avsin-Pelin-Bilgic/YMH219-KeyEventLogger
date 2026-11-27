\# YMH219-KeyEventLogger



Klavye olaylarının (KeyDown/KeyUp) nasıl yakalandığını gösteren eğitsel Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.



\## Kapsam ve Güvenlik Sınırı

Bu uygulama gerçek bir keylogger değildir. Yalnızca kendi penceresi aktifken tuş girişlerini yakalar. Global hook, gizli çalışma, otomatik başlangıç, parola yakalama ve ağ üzerinden veri gönderme \*\*yoktur\*\*.



\## Kullanılan Teknolojiler

\- C# / .NET 10, Windows Forms

\- KeyDown/KeyUp olayları, File işlemleri, LINQ



\## Kurulum ve Çalıştırma

1\. `git clone https://github.com/Avsin-Pelin-Bilgic/YMH219-KeyEventLogger.git`

2\. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio 2026 ile açın.

3\. F5 ile çalıştırın.



\## Temel Özellikler

\- Tuş adı ve zaman bilgisiyle canlı kayıt listesi

\- Başlat / Durdur / Temizle butonları ve renkli kayıt durumu göstergesi

\- Kayıtları .txt dosyasına kaydetme

\- Toplam tuş sayısı ve en sık kullanılan tuşlar



\## Sınıf Yapısı

\- `KeyLogEntry`: tek bir kayıt (zaman, tuş, olay türü)

\- `KeyLogger`: kayıt listesi, durum, istatistik, dosyaya yazma

\- `Form1`: arayüz ve klavye olayları



\## Ekran Görüntüleri

!\[Kayıt açık](screenshots/kayit.png)

!\[Kaydetme](screenshots/kaydet.png)



\## Bilinen Sınırlamalar / Geliştirme Notları

\- Pencere aktif değilken yapılan tuş girişleri kaydedilmez (bilinçli tasarım).



\## Öğrenci

Ad Soyad: Avşin Pelin Bilgiç

Öğrenci No: 250541067

