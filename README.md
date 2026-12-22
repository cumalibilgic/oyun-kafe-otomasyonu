# Oyun Kafe Otomasyonu

PC ve PlayStation masalarının takip edildiği, masaüstü (Windows Forms) bir oyun kafe otomasyonu.
Masalarda oturum açılıp kapatılır, süreye göre ücret otomatik hesaplanır, oturuma ürün siparişi eklenir,
stok takip edilir ve gün sonu raporu alınır. Günlük rapor ekranında, günün verilerini yorumlayan
**yapay zeka destekli bir asistan** (Google Gemini) bulunur.

> Nesne Tabanlı Programlama dersi dönem projesidir.

![Ana ekran](docs/ekranlar/ana-ekran.png)

## Özellikler

- **Salon görünümü:** Tüm masalar kart olarak listelenir. Boş masa yeşil, dolu masa kırmızıdır; dolu kartlarda geçen süre ve anlık ücret görünür. Ekran 30 saniyede bir kendini günceller.
- **Oturum yönetimi:** Masaya müşteri (veya misafir) ile oturum açma, sipariş ekleme/silme, hesap özetini görüp nakit/kart seçerek oturumu kapatma.
- **Masa transferi:** Açık oturum, siparişleriyle birlikte boş bir masaya taşınabilir. Her masada geçen süre o masanın tarifesiyle hesaplanır.
- **Rezervasyon:** Müşteri adına ileri tarihli masa ayırma; aynı masada çakışan saatlere izin verilmez. Rezervasyona 30 dakika kala masa kehribar renge döner ve yalnızca rezervasyon sahibi oturabilir.
- **Masa türüne göre ücret:** PC masaları saatlik ücretle, PlayStation masaları saatlik ücret + 2'den fazla kol için ek kol ücretiyle hesaplanır.
- **Stok takibi:** Sipariş eklendiğinde stoktan düşülür, sipariş silinince geri eklenir. Stoğu 10 ve altına düşen ürünler kırmızı gösterilir.
- **Yönetim ekranları:** Masa, ürün, müşteri ve rezervasyon için ekle / listele / güncelle / sil (CRUD).
- **Günlük rapor:** Seçilen güne ait oturumlar, gelir özeti, nakit/kart dağılımı, masa bazında gelir grafiği, Excel'e ve PDF'e aktarma.
- **PDF hesap fişi:** Oturum kapatılırken istenirse hesap fişi PDF olarak kaydedilir.
- **Yapay zeka asistanı:** Günün oturum, sipariş ve stok verilerini Gemini'ye gönderip özet ve işletme önerisi alma ya da serbest soru sorma (örn. *"Hangi ürünün stoğunu artırmalıyım?"*). Müşteri adı ve telefonu gönderilmez. Ana model yoğunsa kendiliğinden yedek modele geçilir.
- **Doğrulama ve hata mesajları:** Boş/hatalı girişler, dolu masaya yeni oturum, yetersiz stok gibi durumlarda kullanıcıya anlaşılır uyarılar gösterilir.

## Ekran Görüntüleri

| Günlük rapor ve yapay zeka asistanı | Masa yönetimi |
|---|---|
| ![Günlük rapor](docs/ekranlar/gunluk-rapor.png) | ![Masa yönetimi](docs/ekranlar/masa-yonetimi.png) |

| Ürün ve stok yönetimi | Müşteri yönetimi |
|---|---|
| ![Ürün yönetimi](docs/ekranlar/urun-yonetimi.png) | ![Müşteri yönetimi](docs/ekranlar/musteri-yonetimi.png) |

**Rezervasyonlar**

![Rezervasyonlar](docs/ekranlar/rezervasyonlar.png)

| Hesap ve ödeme türü | Masa değiştirme |
|---|---|
| ![Hesap penceresi](docs/ekranlar/hesap.png) | ![Masa değiştirme](docs/ekranlar/masa-degistir.png) |

**PDF çıktıları**

| Hesap fişi | Günlük rapor |
|---|---|
| ![Hesap fişi](docs/ekranlar/hesap-fisi-pdf.png) | ![Günlük rapor PDF](docs/ekranlar/gunluk-rapor-pdf.png) |

PDF'lerdeki kırmızı yazı, DevExpress deneme sürümünün otomatik eklediği uyarıdır.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / Platform | C#, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.1 (RibbonForm, TileControl, GridControl, ChartControl, LookUpEdit vb.) |
| Veritabanı | SQLite |
| Veri erişimi | Entity Framework Core 10 (Code First) |
| Yapay zeka | Google Gemini API (`gemini-3.6-flash`, yoğunlukta `gemini-3.5-flash-lite`), `HttpClient` ile REST çağrısı |

## Mimari

Proje dört katmandan oluşur; her katman yalnızca altındaki katmanı bilir:

```
OyunKafe.UI          → DevExpress formları (arayüz)
OyunKafe.Business    → İş kuralları, servisler, yapay zeka asistanı
OyunKafe.DataAccess  → EF Core DbContext, generic repository
OyunKafe.Entities    → Varlık sınıfları (Masa, Urun, Musteri, Oturum, OturumUrun, Rezervasyon)
```

### Veritabanı

| Tablo | Açıklama | İlişki |
|---|---|---|
| `Masalar` | PC ve PlayStation masaları tek tabloda, `MasaTuru` sütunuyla ayrılır (TPH kalıtımı) | — |
| `Urunler` | Satılan ürünler, fiyat ve stok | — |
| `Musteriler` | Kayıtlı müşteriler | — |
| `Oturumlar` | Bir masada geçirilen süre ve masa ücreti | Masa (zorunlu), Müşteri (isteğe bağlı) |
| `OturumUrunleri` | Oturumda verilen siparişler | Oturum, Ürün |
| `Rezervasyonlar` | Müşteriye belirli saatler için ayrılan masalar | Masa, Müşteri |

Veritabanı dosyası (`oyunkafe.db`) ilk çalıştırmada örnek verilerle birlikte otomatik oluşturulur.

![ER diyagramı](docs/diyagramlar/er.png)

### UML Diyagramları

![Sınıf diyagramı](docs/diyagramlar/sinif-varliklar.png)

Diğer diyagramlar (kullanım durumu, etkinlik, sıra, iletişim, servis sınıfları) [docs/diyagramlar](docs/diyagramlar) klasöründedir.

### OOP Kavramları

| Kavram | Nerede |
|---|---|
| Soyut sınıf ve kalıtım | `Masa` soyut sınıfından türeyen `PcMasa` ve `PlayStationMasa` |
| Çok biçimlilik | `UcretHesapla()` (PlayStation'da ek kol ücreti eklenir), `TurAdi` ve `Ozellik` özellikleri |
| Kapsülleme | `SaatlikUcret`, `Fiyat`, `StokAdedi`, `KolSayisi` property'lerinde değer doğrulaması |
| Arayüz | `IRepository<T>`, `IYapayZekaServisi` |
| Generic yapılar | `Repository<T>`, `List<T>`, `Dictionary<TKey, TValue>` |
| Form kalıtımı (Template Method) | Masa, ürün ve müşteri formları ortak `KayitFormu` temel formundan türer |
| İstisna yönetimi | Özel `IsKuraliException` sınıfı; arayüzdeki tüm hatalar `Islem` sınıfında tek noktadan ele alınır |

## Kurulum ve Çalıştırma

### Hazır Kurulum Dosyası

Uygulamayı yalnızca kullanmak için [OyunKafeKurulum.exe](https://github.com/cumalibilgic/oyun-kafe-otomasyonu/releases/latest/download/OyunKafeKurulum.exe)
dosyasını indirip çalıştırmak yeterlidir; .NET veya başka bir program gerekmez. Dosya dijital olarak imzalı olmadığı için
Windows uyarı gösterebilir: **Ek bilgi > Yine de çalıştır**.

Kaynak koddan çalıştırmak için aşağıdaki adımları izleyin.

### Gereksinimler

- Windows 10/11
- [Visual Studio 2026](https://visualstudio.microsoft.com/) (".NET masaüstü geliştirme" iş yükü ile)
- .NET 10 SDK
- [DevExpress WinForms 26.1](https://www.devexpress.com/products/try/) (30 günlük ücretsiz deneme sürümü yeterlidir)

Ayrı bir veritabanı sunucusu kurmaya gerek yoktur; SQLite dosya tabanlıdır.

### Adımlar

1. Repoyu klonlayın:
   ```powershell
   git clone https://github.com/cumalibilgic/oyun-kafe-otomasyonu.git
   ```
2. `OyunKafe/OyunKafe.slnx` dosyasını Visual Studio ile açın.
3. Başlangıç projesi olarak `OyunKafe.UI` seçili olmalıdır. **F5** ile çalıştırın.
   NuGet paketleri ilk derlemede otomatik indirilir.

Komut satırından çalıştırmak için:

```powershell
dotnet run --project OyunKafe/OyunKafe.UI
```

### Kurulum Dosyası Oluşturma

[Inno Setup 6](https://jrsoftware.org/isinfo.php) kurulu olmalıdır. Betik uygulamayı .NET ile birlikte yayımlar ve
`kurulum/cikti/OyunKafeKurulum.exe` dosyasını oluşturur:

```powershell
powershell -ExecutionPolicy Bypass -File kurulum/olustur.ps1
```

### Testleri Çalıştırma

Ücret hesabı, oturum, stok, kayıt kuralları ve yapay zeka servisi xUnit testleriyle doğrulanır. Testler kendi geçici veritabanını kullanır,
uygulamanın verisine dokunmaz.

```powershell
dotnet test OyunKafe/OyunKafe.Tests
```

### Yapay Zeka Asistanını Etkinleştirme

Yapay zeka özelliği bir Gemini API anahtarı gerektirir. Anahtar güvenlik nedeniyle **kodda veya repoda tutulmaz**;
uygulama onu `GEMINI_API_KEY` ortam değişkeninden okur. Anahtar tanımlı değilse uygulama yine çalışır,
yalnızca asistan butonları bu konuda uyarı verir.

1. [Google AI Studio](https://aistudio.google.com/apikey) üzerinden ücretsiz bir API anahtarı oluşturun.
2. PowerShell'de anahtarı kullanıcı ortam değişkeni olarak kaydedin:
   ```powershell
   [Environment]::SetEnvironmentVariable("GEMINI_API_KEY", "anahtariniz", "User")
   ```
3. Değişkenin görülmesi için Visual Studio'yu kapatıp yeniden açın.
4. Uygulamada **Günlük Rapor** ekranını açıp **"Günü Özetle ve Öneri Ver"** butonuna basın.

## Proje Yapısı

```
OyunKafe/
├── OyunKafe.Entities/      Masa, PcMasa, PlayStationMasa, Urun, Musteri, Oturum, OturumUrun, Rezervasyon, OdemeTuru
├── OyunKafe.DataAccess/    OyunKafeContext, IRepository<T>, Repository<T>, Migrations
├── OyunKafe.Business/      MasaServisi, UrunServisi, MusteriServisi, OturumServisi, RezervasyonServisi
│   └── YapayZeka/          IYapayZekaServisi, GeminiServisi, RaporAsistani
├── OyunKafe.Tests/         Ücret, oturum, stok ve kayıt kurallarının birim testleri
└── OyunKafe.UI/            AnaForm, KayitFormu, MasalarForm, UrunlerForm, MusterilerForm, GunlukRaporForm, MasaSecForm, HesapForm, RezervasyonlarForm
    ├── Raporlar/           PDF çıktıları: TemelRapor, HesapFisi, GunlukRaporCiktisi
    ├── Modeller/           Izgaralarda gösterilen satır modelleri
    └── Yardimcilar/        Ortak hata yönetimi ve görünüm yardımcıları
```
