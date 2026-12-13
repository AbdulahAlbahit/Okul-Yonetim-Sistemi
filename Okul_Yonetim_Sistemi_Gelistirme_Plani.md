# Okul Yönetim Sistemi - Yeni Modüller Mimari ve Uygulama Planı

Bu belge; projeye MEB (e-Okul) standartlarında kazandırılması hedeflenen **Akademik Yıl & Dönem**, **Devamsızlık (Yoklama)** ve **Bildirim & Duyuru** modüllerinin Clean Architecture prensiplerine uygun mimari tasarımını, veri modellerini, iş kurallarını ve fazlandırma planını içerir.

---

## 🏗️ 1. Genel Mimari Bağımlılık Haritası

Yeni eklenecek modüller mevcut sisteme entegre edilirken bağımlılık sırası şu şekilde olmalıdır:

```mermaid
flowchart TD
    AY["1. Akademik Yıl & Dönem Modülü<br/>(Omurga / Tarihsel Bağlam)"]
    DEV["2. Devamsızlık Modülü<br/>(Dönem + Öğrenci + Sınıf)"]
    BIL["3. Bildirim & Duyuru Modülü<br/>(Olay Tetikleyicileri + Kullanıcılar)"]
    
    MEVCUT["Mevcut Sistem<br/>(User, Ogrenci, Personel, Sinif, Ders, Sinav)"]
    
    MEVCUT --> AY
    AY --> DEV
    MEVCUT --> DEV
    DEV -.->|"Devamsızlık Girilince"| BIL
    MEVCUT -.->|"Not / Sınav Girilince"| BIL
```

> [!IMPORTANT]
> **Neden önce Akademik Yıl & Dönem?**
> Bir öğrencinin devamsızlığı veya sınav notları tek bir havuzda birikemez. MEB standartlarında devamsızlık ve başarı durumu **Dönem bazlı (1. Dönem / 2. Dönem)** ve **Eğitim-Öğretim Yılı (örn: 2025-2026)** bazında tutulur ve arşivlenir. Bu yüzden ilk inşa edilmesi gereken omurga Dönem modülüdür.

---

## 📅 2. Modül 1: Akademik Yıl ve Dönem Modülü

### 2.1. Domain Varlıkları (Entities & Enums)

```csharp
// Domain/Entity/AkademikYil.cs
public class AkademikYil
{
    public int Id { get; set; }
    public string Ad { get; set; } // Örn: "2025-2026"
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public bool IsActive { get; set; } // Sistemde sadece 1 yıl aktif olabilir
    public ICollection<Donem> Donemler { get; set; }
}

// Domain/Entity/Donem.cs
public class Donem
{
    public int Id { get; set; }
    public int AkademikYilId { get; set; }
    public AkademikYil AkademikYil { get; set; }
    public string Ad { get; set; } // Örn: "1. Dönem", "2. Dönem"
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly BitisTarihi { get; set; }
    public bool IsActive { get; set; } // Sistemde o an yürütülen aktif dönem
}
```

### 2.2. Mevcut Entity'lere Etkisi
* `Sinav`, `Program` ve yeni `Devamsizlik` tablolarına `DonemId` yabancı anahtarı (FK) eklenir. Böylece geçmiş dönemlerin ders programları ve sınav sonuçları geçmişe dönük korunur.

### 2.3. Yetkilendirme ve İş Kuralları
* **Yalnızca Müdür (`Mudur`)**: Yıl ve Dönem açabilir, aktif dönemi değiştirebilir (`SetActiveTerm`).
* **Otomatik Aktiflik Kontrolü**: Yeni bir dönem aktif yapıldığında, önceki aktif dönemin `IsActive` değeri otomatik `false` yapılır.

---

## 📋 3. Modül 2: Devamsızlık (Yoklama) Modülü

MEB sisteminde devamsızlık takibi; öğrencinin ders saatine ve gün tipine göre işlenir ve sınıf geçme durumunu doğrudan etkiler.

### 3.1. Domain Varlıkları

```csharp
// Domain/Entity/DevamsizlikTuru.cs
public enum DevamsizlikTuru
{
    Ozursuz = 1,       // Normal devamsızlık
    Ozurlu = 2,        // Raporlu, sevkli veya veli izin dilekçeli
    Faaliyet = 3       // Okul temsili, spor/bilim etkinliği (devamsızlıktan sayılmaz)
}

// Domain/Entity/DevamsizlikDurumu.cs
public enum DevamsizlikSuresi
{
    TamGun = 1,        // 1.0 gün
    YarimGun = 2,      // 0.5 gün
    DersSaati = 3      // Tekil ders saati (Lise tipi yoklama için)
}

// Domain/Entity/Devamsizlik.cs
public class Devamsizlik
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; }

    public int DonemId { get; set; }
    public Donem Donem { get; set; }

    public int? DersId { get; set; } // Ders bazlı yoklama ise dolu, gün bazlıysa null
    public Ders Ders { get; set; }

    public DateOnly Tarih { get; set; }
    public DevamsizlikTuru Tur { get; set; }
    public DevamsizlikSuresi Sure { get; set; }
    public float GunKarsiligi { get; set; } // 1.0, 0.5 veya (1.0 / GunlukDersSaati)
    public string? Aciklama { get; set; } // Örn: "Rapor No: 5432"

    public int KaydedenPersonelId { get; set; }
    public Personel KaydedenPersonel { get; set; }
}
```

### 3.2. İş Kuralları & MEB Standartları (Business Logic)
1. **Toplu Yoklama Girişi:**
   * Öğretmen sınıfa girdiğinde, sınıftaki tüm öğrencilerin listesini çeker ve sadece gelmeyenleri işaretleyerek tek bir payload ile sunucuya iletir (`BulkAttendanceDto`).
2. **Kritik Sınır & Uyarı Mantığı:**
   * **Özürsüz Sınırı:** 10 Gün. (Özürsüz 10 günü aşan öğrenci MEB mevzuatına göre başarısız sayılır).
   * **Toplam Sınır:** 30 Gün (Özürlü + Özürsüz).
   * Öğrenci özeti sorgulandığında sistem şu alanları hesaplar:
     * `ToplamOzursuzGun`
     * `ToplamOzurluGun`
     * `GenelToplam`
     * `KritikSinirAsildiMi` (bool)
     * `KalanOzursuzHakki`
3. **Özürlüye Çevirme Yetkisi:**
   * Öğretmen sadece devamsızlık kaydı açabilir.
   * Veli rapor getirdiğinde devamsızlığı `Ozursuz`'den `Ozurlu`'ye çevirme işlemi yalnızca **Müdür** veya **Müdür Yardımcısı** tarafından yapılabilir.

---

## 🔔 4. Modül 3: Bildirim & Duyuru Modülü

Okul içinde bilgi akışını sağlamak için iki ayrı katmandan oluşur: **Toplu Duyurular** (1-çok sınıf veya tüm okul) ve **Kullanıcıya Özel Bildirimler** (kısmi otomatik + tamamen manuel gönderim desteği).

> [!NOTE]
> **Tasarım Kararları (Revize):**
> - `Duyuru` artık **birden fazla sınıfa veya tüm okula** gönderilebilir. (Ara tablo: `DuyuruSinif`)
> - **Not girildiğinde otomatik bildirim OLMAYACAK** — gereksiz gürültü yaratır.
> - **Devamsızlık kritik eşiği** (7. ve 9. gün) sisteme otomatik işlenir.
> - **Öğretmen**, istediği zaman bir öğrenciye elle **manuel bildirim** gönderebilir.

### 4.1. Domain Varlıkları

```csharp
// Domain/Entity/Duyuru.cs
// Duyuru birden fazla sınıfa veya tüm okula gönderilebilir.
// HedefSiniflar boşsa → Tüm Okul duyurusudur.
public class Duyuru
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public string Icerik { get; set; }
    public DateTime YayinTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? GecerlilikTarihi { get; set; }

    // null ise tüm roller görür; değer varsa yalnızca o rol görür
    // Örn: Sadece öğretmenlere yönelik duyuru
    public Role? HedefRol { get; set; }

    // ⬇ Çoklu sınıf hedefi için ara tablo (Many-to-Many)
    // Boş liste → Tüm Okul duyurusudur
    public ICollection<DuyuruSinif> HedefSiniflar { get; set; } = new List<DuyuruSinif>();

    public int YayinlayanPersonelId { get; set; }
    public Personel YayinlayanPersonel { get; set; }
}

// Domain/Entity/DuyuruSinif.cs  → Ara Tablo (Duyuru ↔ Sinif)
public class DuyuruSinif
{
    public int DuyuruId { get; set; }
    public Duyuru Duyuru { get; set; }

    public int SinifId { get; set; }
    public Sinif Sinif { get; set; }
}

// Domain/Entity/Bildirim.cs
// Sisteme otomatik veya yetkili kullanıcı tarafından elle oluşturulan bildirimler.
public class Bildirim
{
    public int Id { get; set; }

    public int UserId { get; set; }         // Alıcı (öğrenci veya öğretmen)
    public User User { get; set; }

    public int? GonderenPersonelId { get; set; }  // Manuel gönderimde dolu; otomatik ise null
    public Personel GonderenPersonel { get; set; }

    public string Baslik { get; set; }
    public string Mesaj { get; set; }
    public BildirimTipi Tip { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum BildirimTipi
{
    // ✅ OTOMATİK — Sistem tarafından tetiklenir
    DevamsizlikSinirUyarisi = 1,  // Özürsüz 7. ve 9. gün otomatik uyarı

    // ✅ MANUEL — Yetkili kullanıcı tarafından elle gönderilir
    OgretmenMesaji = 2,    // Öğretmen → belirli öğrenciye mesaj/uyarı
    MudurDuyurusu = 3,     // Müdür/Yrd. → bireysel bildirim (Duyuru değil, kişisel mesaj)

    Genel = 4              // Rezerv / gelecek kullanım
}
```

### 4.2. Duyuru Hedefleme Mantığı

| Senaryo | `HedefRol` | `HedefSiniflar` |
|:---|:---|:---|
| **Tüm okula** (örn: Yarı tatil) | `null` | Boş liste |
| **Sadece öğretmenlere** | `Ogretmen` | Boş liste |
| **9-A ve 9-B sınıflarına** | `null` veya `Ogrenci` | `[{SinifId:1}, {SinifId:2}]` |
| **Belirli bir sınıfa** (örn: 10-C) | `null` | `[{SinifId:5}]` |

### 4.3. Bildirim Tetikleme Kuralları

**🤖 Otomatik (sistem yapar):**
- Devamsızlık kaydedildiğinde özürsüz gün sayısı **7'ye** ulaştıysa → öğrenciye uyarı bildirimi
- Devamsızlık kaydedildiğinde özürsüz gün sayısı **9'a** ulaştıysa → öğrenciye kritik uyarı bildirimi

**👩‍🏫 Manuel (öğretmen yapar):**
- `POST /Bildirim/manuel` ile öğretmen istediği öğrenciye istediği mesajı gönderebilir
- Örn: *"Proje ödevinizi yarına kadar teslim etmeniz gerekiyor."*
- Birden fazla öğrenciye aynı anda toplu bildirim gönderilebilir

**❌ Otomatik OLMAYAN (bilinçli karar):**
- Not girilmesi → Bildirim yok (gürültü yaratır, gerek yok)
- Devamsızlık yazılması → Sadece **kritik eşik** aşıldığında bildirim gelir, her yoklama için değil

---

## 📊 5. Veritabanı İlişkileri (ER Diyagramı)

```mermaid
erDiagram
    AkademikYil ||--o{ Donem : "barındırır"
    Donem ||--o{ Devamsizlik : "kapsar"
    Donem ||--o{ Sinav : "ait_olur"
    Donem ||--o{ Program : "gecerlidir"

    Ogrenci ||--o{ Devamsizlik : "devamsizlik_yapar"
    Personel ||--o{ Devamsizlik : "yoklama_alir"

    User ||--o{ Bildirim : "alir"
    Personel ||--o{ Bildirim : "manuel_gonderir"

    Personel ||--o{ Duyuru : "yayinlar"
    Duyuru ||--o{ DuyuruSinif : "hedef_siniflar"
    Sinif ||--o{ DuyuruSinif : "duyuruya_dahil"
```

> [!NOTE]
> `DuyuruSinif` ara tablosu sayesinde bir duyuru **sıfır veya daha fazla sınıfa** bağlanabilir.
> Hiç sınıf bağlı değilse duyuru **tüm okula** açıktır.

---

## 🚀 6. Adım Adım Uygulama Yol Haritası (Fazlandırma)

| Faz | Kapsam | Yapılacak İşler |
| :--- | :--- | :--- |
| **Faz 1: Dönem Omurgası** | `AkademikYil` & `Donem` | • Domain entity'leri ve interface'lerin yazılması<br/>• DbContext mapping ve ilk migration<br/>• `IDonemService` & `DonemController`<br/>• Aktif dönem yönetimi |
| **Faz 2: Devamsızlık Sistemi** | `Devamsizlik` | • Devamsızlık modelleri ve repository'si<br/>• Toplu yoklama DTO ve servisi<br/>• Öğrenci devamsızlık özet ve baraj kontrol algoritması<br/>• Öğretmen & Müdür yetki kontrolleri |
| **Faz 3: Duyuru & Bildirim** | `Duyuru`, `DuyuruSinif`, `Bildirim` | • `Duyuru` CRUD + çoklu sınıf hedefleme (`DuyuruSinif` ara tablosu)<br/>• Tüm okul / belirli sınıflar / belirli rol bazlı filtreleme<br/>• `IBildirimService` (bildirim listeleme/okundu işaretleme)<br/>• Manuel bildirim endpoint'i (`POST /Bildirim/manuel`)<br/>• Devamsızlık servisine kritik eşik (7./9. gün) otomatik bildirim tetikleyicisi ekleme |
| **Faz 4: Entegrasyon & Test** | Docker & Testler | • `docker-compose up --build` ile migration doğrulaması<br/>• Swagger ve Postman uçtan uca senaryo testleri |

---

> [!TIP]
> Bu planın uygulanmasına karar verildiğinde, mevcut hiçbir çalışan yapı (Auth, Öğrenci, Personel, Program, Sınav) kırılmadan, yukarıdaki faz sırasıyla geriye dönük uyumlu (backward-compatible) şekilde adım adım kodlanabilir.
