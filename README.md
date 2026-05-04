#Hospital Appointment System (Hastane Randevu Sistemi)

Bu proje, staj sürecinde geliştirilmiş olan **C# Windows Forms ve SQL Server tabanlı bir hastane randevu yönetim sistemidir**. Sistem, hastaların randevu oluşturmasını, doktor-hastane ilişkilerinin yönetilmesini ve verilerin veritabanı üzerinden etkin bir şekilde kontrol edilmesini sağlar.

---

##Proje Amacı

Bu projenin amacı:

* Hastane süreçlerini dijital ortama taşımak
* Randevu yönetimini kolaylaştırmak
* Veritabanı tabanlı sistem tasarımı geliştirmek
* Katmanlı mimari kullanarak sürdürülebilir bir yapı kurmak

---

## Özellikler

* Doktor yönetimi (ekleme, silme, güncelleme)
* Hastane ve konum yönetimi
* Hasta kayıt sistemi
* Randevu oluşturma ve listeleme
* Doktor - Hastane eşleştirme
* Uzmanlık bazlı filtreleme
* Stored Procedure (SP) tabanlı veri işlemleri

---

##Kullanılan Teknolojiler

* C# (Windows Forms)
* Microsoft SQL Server
* ADO.NET
* Stored Procedures (SP)
* Katmanlı Mimari:

  * Model
  * Service
  * Form (UI)

---

##Proje Yapısı

```text
HASTANE_PROJE/
│
├── Model/           → Veri modelleri
├── Service/         → İş mantığı (Business Logic)
├── SqlHelper/       → Veritabanı bağlantı yardımcıları
├── Forms/           → Kullanıcı arayüzleri (Windows Forms)
├── Program.cs       → Uygulama başlangıç noktası
```

---

##Veritabanı Yapısı

Projede aşağıdaki temel tablolar kullanılmaktadır:

* Hastalar
* Doktorlar
* Randevular
* Hastane_Adlari
* Konumlar
* Uzmanliklar
* DoktorHastane

Tüm veri işlemleri **Stored Procedure (SP)** üzerinden yapılmaktadır.

---

##Kurulum ve Çalıştırma

1. Projeyi klonlayın:

```bash
git clone https://github.com/bussekkara/hospital-appointment-system.git
```

2. SQL Server üzerinde veritabanını oluşturun

3. Gerekli tabloları ve stored procedure’leri ekleyin

4. `App.config` dosyasındaki connection string’i güncelleyin

5. Visual Studio ile projeyi açıp çalıştırın


Geliştirici

**Buse Kara**
Karadeniz Teknik Üniversitesi – Bilgisayar Bilimleri



##Not

Bu proje, yazılım geliştirme sürecinde:

* Veritabanı yönetimi
* Katmanlı mimari
* UI geliştirme
* CRUD operasyonları

konularında deneyim kazanmak amacıyla geliştirilmiştir.
