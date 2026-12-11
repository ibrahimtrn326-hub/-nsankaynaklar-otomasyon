# Bordro, İzin & Performans Takip Sistemi

C# Windows Forms ve SQL Server kullanılarak geliştirilmiş, personel yönetimi süreçlerini kolaylaştırmayı amaçlayan bir İnsan Kaynakları Otomasyon Sistemidir.

Proje kapsamında personel kayıtları, bordro hesaplamaları, yıllık izin takibi ve performans değerlendirme işlemleri tek bir uygulama üzerinden gerçekleştirilebilmektedir.

## Özellikler

### 1. Personel Yönetimi
- Personel ekleme, silme ve güncelleme işlemleri
- Personel bilgilerinin listelenmesi
- Yönetici ve normal personel ayrımı
- Maaş ve prim bilgilerinin yönetimi

### 2. Bordro Yönetimi
- Personel kıdem süresinin hesaplanması
- Brüt maaş ve net maaş hesaplama işlemleri
- Prim bilgilerinin bordroya dahil edilmesi
- Maaş kesintilerinin hesaplanması
- Dönemsel bordro kayıtlarının tutulması

### 3. İzin Yönetimi
- Personel bazında yıllık izin hakkının hesaplanması
- Kıdem süresine göre izin hakkının belirlenmesi
- İzin talebi oluşturma
- İzin taleplerini onaylama
- Kullanılan ve kalan izin günlerinin takibi

### 4. Performans Yönetimi
- Personel bazında performans değerlendirmesi
- Dönemsel KPI hedefleri belirleme
- Hedef ve gerçekleşen değerlerin karşılaştırılması
- Başarı oranının otomatik hesaplanması
- Performans değerlendirmelerinin kaydedilmesi ve listelenmesi

## Kullanılan Teknolojiler

- C#
- .NET Windows Forms
- Microsoft SQL Server
- ADO.NET
- Visual Studio

## Nesne Tabanlı Programlama (OOP)

Projede nesne tabanlı programlamanın temel prensipleri uygulanmıştır.

| OOP Prensibi | Projedeki Kullanımı |
|---|---|
| Encapsulation (Kapsülleme) | Personel sınıfında maaş bilgisinin kontrollü yönetimi |
| Inheritance (Kalıtım) | Yönetici sınıfının Personel sınıfından türetilmesi |
| Polymorphism (Çok Biçimlilik) | Maaş hesaplama metodunun override edilmesi |
| Abstraction (Soyutlama) | Bordro hesaplayıcı abstract sınıfı |
| Interface | Performans hesaplayıcı interface'i |

## Veritabanı

Uygulamada Microsoft SQL Server kullanılmıştır.

Veritabanı adı: `InsanKaynaklariDb`

Kullanılan temel tablolar:
- Personeller
- Bordrolar
- Izinler
- Performanslar

## Kurulum

1. Projeyi GitHub üzerinden bilgisayarınıza indirin veya klonlayın.
2. Projeyi Visual Studio ile açın.
3. SQL Server üzerinde `InsanKaynaklariDb` isimli veritabanını oluşturun.
4. Projede bulunan veritabanı bağlantı sınıfındaki bağlantı cümlesini kendi SQL Server ortamınıza göre düzenleyin.
5. Gerekli veritabanı tablolarını oluşturun.
6. Projeyi derleyerek çalıştırın.

Örnek bağlantı cümlesi:

```csharp
@"Data Source=.\SQLEXPRESS;Initial Catalog=InsanKaynaklariDb;Integrated Security=True;TrustServerCertificate=True"
```

## Projenin Amacı

Bu proje, nesne tabanlı programlama prensiplerinin gerçek bir uygulama senaryosu üzerinde kullanılmasını ve insan kaynakları süreçlerinin dijital ortamda yönetilmesini amaçlamaktadır.

---

**Geliştirme:** C# Windows Forms & SQL Server

**Proje Türü:** Üniversite Nesne Tabanlı Programlama Projesi
