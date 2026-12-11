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


<img width="1065" height="623" alt="Ekran görüntüsü 2026-12-11 161624" src="https://github.com/user-attachments/assets/70c9b6e6-5036-407b-b745-1b42f43085d4" />

<img width="1457" height="707" alt="Ekran görüntüsü 2026-12-11 161634" src="https://github.com/user-attachments/assets/a9da0654-b10f-4e55-9d90-aa3f9fcf1736" />

<img width="1457" height="842" alt="Ekran görüntüsü 2026-12-11 161651" src="https://github.com/user-attachments/assets/b573fd06-09d0-459e-a569-c2827bfbc365" />
<img width="1398" height="766" alt="Ekran görüntüsü 2026-12-11 161701" src="https://github.com/user-attachments/assets/237a833f-931f-4ee3-8447-91a6308baffc" />
<img width="1327" height="721" alt="Ekran görüntüsü 2026-12-11 161709" src="https://github.com/user-attachments/assets/d8d956b5-1166-4e59-9433-9ffc35a0dad6" />

