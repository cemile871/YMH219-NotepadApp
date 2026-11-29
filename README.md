# YMH219 - Not Defteri Uygulaması

## Projenin Amacı

C# Windows Forms kullanılarak geliştirilen, notların kalıcı olarak saklanmasını sağlayan bir not defteri uygulamasıdır.

## Kullanılan Teknolojiler

- C#
- .NET 10
- Windows Forms
- Visual Studio Community 2026
- System.IO
- System.Text.Json
- Git ve GitHub

Harici NuGet paketi kullanılmamıştır.

## Uygulamanın Özellikleri

- Not ekleme, listeleme, düzenleme ve silme
- JSON formatında veri saklama
- Otomatik kaydetme ve yükleme
- TXT dosyasına dışa aktarma
- Oluşturulma ve düzenlenme tarihleri
- Başlığa ve içeriğe göre arama
- Try-catch ile hata yönetimi
- Not sınıfı ve List koleksiyonu

## Kurulum ve Çalıştırma

1. GitHub deposunu indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. .NET 10 SDK'nın kurulu olduğundan emin olun.
4. F5 tuşuna basarak uygulamayı çalıştırın.

## Veri Saklama

Notlar JSON formatında yerel bilgisayarda saklanır.
Uygulama kapatılıp açıldığında kayıtlı notlar otomatik olarak yüklenir.

## Ekran Görüntüleri

### Ana Ekran

![Ana Ekran](screenshots/01-ana-ekran.png)

### TXT Dışa Aktarma

![TXT Aktarma](screenshots/02-txt-aktar.png)

## Bilinen Sınırlamalar

- Yalnızca Windows işletim sisteminde çalışır.
- Veriler yerel bilgisayarda saklanır.
- Kategori ve etiket desteği bulunmamaktadır.

## Öğrenci Bilgileri

- Ad Soyad: ADINIZ SOYADINIZ
- Öğrenci Numarası: NUMARANIZ
- Ders: Nesne Tabanlı Programlama (YMH 219)
