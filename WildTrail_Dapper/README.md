# 🏕️ WildTrail — Kamp & Doğa Turu Yönetim Sistemi

ASP.NET Core MVC + Dapper ORM kullanılarak geliştirilmiş, 1.000.000+ satır veri üzerinde çalışan yüksek performanslı bir kamp yönetim sistemidir.

---

## 🚀 Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| ASP.NET Core MVC (.NET 6) | Web framework |
| Dapper 2.1.72 | Micro ORM |
| Microsoft.Data.SqlClient | SQL Server bağlantısı |
| SQL Server Express | Veritabanı |
| Bootstrap 5 | UI framework |
| Bootstrap Icons | İkon seti |
| Chart.js | Grafik kütüphanesi |
| Bogus | Test verisi üretimi |

---

## 📋 Proje Özellikleri

### Sayfa 1 — Yönetici Dashboard
- Toplam rezervasyon, gelir, müşteri ve kamp alanı istatistikleri
- Rezervasyon durum dağılımı (Donut grafik)
- Aylık gelir grafiği (Son 12 ay)
- En çok rezervasyon alan kamp alanları
- Durum özeti tablosu

### Sayfa 2 — CRUD İşlemleri
- Rezervasyon ekleme, düzenleme, silme
- Kamp alanı yönetimi
- Müşteri yönetimi
- Rehber yönetimi
- Ekipman yönetimi

### Sayfa 3 — Listeleme & Filtreleme
- 1.000.000 rezervasyon üzerinde sayfalama (12'şer kayıt)
- Backend'de çoklu filtreleme:
  - Müşteri adı
  - Durum
  - Kamp alanı
  - Başlangıç / Bitiş tarihi
- WITH (NOLOCK) ile yüksek performanslı sorgular

---

## 🗄️ Veritabanı Şeması

```
Regions             (10 kayıt)
CampSites           (200 kayıt)
Trails              (804 kayıt)
Guides              (500 kayıt)
Equipment           (15 kayıt)
Customers           (50.000 kayıt)
Reservations        (1.000.000 kayıt)
ReservationEquipment(2.000.000+ kayıt)
TrailLogs           (500.000+ kayıt)
─────────────────────────────────────
Toplam: 3.500.000+ satır
```

---

## 🏗️ Proje Mimarisi

```
WildTrail_Dapper/
├── Controllers/
│   ├── DashboardController.cs
│   ├── ReservationController.cs
│   ├── CampSiteController.cs
│   ├── CustomerController.cs
│   ├── GuideController.cs
│   └── EquipmentController.cs
├── Data/
│   └── DbConnectionFactory.cs
├── Models/
│   ├── Entities/
│   └── ViewModels/
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/
└── Views/
    ├── Dashboard/
    ├── Reservation/
    ├── CampSite/
    ├── Customer/
    ├── Guide/
    └── Equipment/

WildTrail_DataGenerator/
└── Program.cs  ← 3.5M satır veri üretir
```

---

## ⚙️ Kurulum

### Gereksinimler
- .NET 6 SDK
- SQL Server Express
- Visual Studio 2022

### 1. Repoyu klonla
```bash
git clone https://github.com/kullanici-adin/WildTrail_Dapper.git
```

### 2. appsettings.json oluştur
`appsettings.example.json` dosyasını kopyala, adını `appsettings.json` yap ve kendi SQL Server bilgilerini gir:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SENIN_SERVER_ADIN\\SQLEXPRESS;Database=WildTrailDB;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

### 3. Veritabanını oluştur
SSMS'de CREATE TABLE scriptlerini çalıştır.

### 4. Veri üret
`WildTrail_DataGenerator` projesini çalıştır — CSV dosyaları oluşur.

### 5. BULK INSERT ile verileri aktar
SSMS'de BULK INSERT scriptini çalıştır.

### 6. Projeyi çalıştır
`WildTrail_Dapper` projesini IIS Express ile çalıştır.

---

## 📊 Performans

| Sorgu | Süre |
|---|---|
| Dashboard istatistikleri | ~1-2 sn |
| Rezervasyon listesi (filtresiz) | ~1 sn |
| Rezervasyon listesi (filtreli) | ~2-3 sn |

> Dapper + WITH (NOLOCK) + Index kombinasyonu ile 1M+ satırda yüksek performans sağlanmıştır.

---

## 📄 Lisans

MIT License