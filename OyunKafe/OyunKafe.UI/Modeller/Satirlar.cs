using System.ComponentModel;
using OyunKafe.Entities;

namespace OyunKafe.UI.Modeller
{
    // Izgaralarda (GridControl) gosterilen satir modelleri.
    // Entity'lerin hesaplanan degerlerini kullaniciya uygun kolonlara donusturur.

    public class MasaSatiri
    {
        public MasaSatiri(Masa masa)
        {
            Id = masa.Id;
            Ad = masa.Ad;
            Tur = masa.TurAdi;
            SaatlikUcret = masa.SaatlikUcret;
            Ozellik = masa.Ozellik;
            Durum = masa.DoluMu ? "Dolu" : "Boş";
        }

        public int Id { get; }
        [DisplayName("Masa")] public string Ad { get; }
        [DisplayName("Tür")] public string Tur { get; }
        [DisplayName("Saatlik Ücret")] public decimal SaatlikUcret { get; }
        [DisplayName("Özellik")] public string Ozellik { get; }
        [DisplayName("Durum")] public string Durum { get; }
    }

    public class SiparisSatiri
    {
        public SiparisSatiri(OturumUrun siparis)
        {
            Id = siparis.Id;
            UrunAdi = siparis.Urun.Ad;
            Adet = siparis.Adet;
            BirimFiyat = siparis.BirimFiyat;
            Tutar = siparis.Tutar;
        }

        public int Id { get; }
        public string UrunAdi { get; }
        public int Adet { get; }
        public decimal BirimFiyat { get; }
        public decimal Tutar { get; }
    }

    public class RezervasyonSatiri
    {
        public RezervasyonSatiri(Rezervasyon rezervasyon)
        {
            Id = rezervasyon.Id;
            Masa = rezervasyon.Masa.Ad;
            Musteri = rezervasyon.Musteri.AdSoyad;
            Telefon = rezervasyon.Musteri.Telefon;
            Baslangic = rezervasyon.Baslangic;
            Sure = $"{rezervasyon.SureDakika} dk";
            Durum = rezervasyon.Geldi ? "Geldi"
                : rezervasyon.Bitis < DateTime.Now ? "Gelmedi"
                : "Bekliyor";
        }

        public int Id { get; }
        [DisplayName("Masa")] public string Masa { get; }
        [DisplayName("Müşteri")] public string Musteri { get; }
        [DisplayName("Telefon")] public string? Telefon { get; }
        [DisplayName("Başlangıç")] public DateTime Baslangic { get; }
        [DisplayName("Süre")] public string Sure { get; }
        [DisplayName("Durum")] public string Durum { get; }
    }

    public class OturumSatiri
    {
        public OturumSatiri(Oturum oturum)
        {
            Id = oturum.Id;
            Masa = oturum.Masa.Ad;
            Tur = oturum.Masa.TurAdi;
            Musteri = oturum.Musteri?.AdSoyad ?? "Misafir";
            Baslangic = oturum.BaslangicZamani;
            Bitis = oturum.BitisZamani;
            Sure = Yardimcilar.Gorunum.SureMetni(oturum.Sure);
            MasaUcreti = oturum.GuncelMasaUcreti;
            SiparisTutari = oturum.Siparisler.Sum(s => s.Tutar);
            Toplam = MasaUcreti + SiparisTutari;
            Odeme = oturum.Odeme?.ToString() ?? "-";
            Durum = oturum.AktifMi ? "Devam ediyor" : "Kapandı";
        }

        public int Id { get; }
        [DisplayName("Masa")] public string Masa { get; }
        [DisplayName("Tür")] public string Tur { get; }
        [DisplayName("Müşteri")] public string Musteri { get; }
        [DisplayName("Başlangıç")] public DateTime Baslangic { get; }
        [DisplayName("Bitiş")] public DateTime? Bitis { get; }
        [DisplayName("Süre")] public string Sure { get; }
        [DisplayName("Masa Ücreti")] public decimal MasaUcreti { get; }
        [DisplayName("Sipariş")] public decimal SiparisTutari { get; }
        [DisplayName("Toplam")] public decimal Toplam { get; }
        [DisplayName("Ödeme")] public string Odeme { get; }
        [DisplayName("Durum")] public string Durum { get; }
    }
}
