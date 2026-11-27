using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services
{
    public class OlayKayitYoneticisi
    {
        public List<TusOlayKaydi> Kayitlar { get; } = new List<TusOlayKaydi>();
        public bool KayitAktif { get; set; } = false;

        public void OlayEkle(string olayTuru, string tusAdi, int tusKodu, string modifikatorler, DateTime? ozelZaman = null)
        {
            if (!KayitAktif)
                return;

            Kayitlar.Add(new TusOlayKaydi
            {
                Zaman = ozelZaman ?? DateTime.Now,
                OlayTuru = olayTuru,
                TusAdi = tusAdi,
                TusKodu = tusKodu,
                Modifikatorler = string.IsNullOrWhiteSpace(modifikatorler) ? "Yok" : modifikatorler
            });
        }

        public void Temizle()
        {
            Kayitlar.Clear();
        }

        public List<TusOlayKaydi> Filtrele(DateTime baslangic, DateTime bitis, string tusFiltresi)
        {
            string aranan = (tusFiltresi ?? "").Trim().ToLowerInvariant();
            return Kayitlar.Where(k =>
                k.Zaman >= baslangic &&
                k.Zaman <= bitis &&
                (string.IsNullOrEmpty(aranan) || k.TusAdi.ToLowerInvariant().Contains(aranan) || k.OlayTuru.ToLowerInvariant().Contains(aranan))
            ).ToList();
        }

        public List<(string TusAdi, int Adet)> EnSikKullanilanTuslariGetir(int limit = 6)
        {
            return Kayitlar
                .Where(k => k.OlayTuru == "KeyDown")
                .GroupBy(k => k.TusAdi)
                .Select(g => (TusAdi: g.Key, Adet: g.Count()))
                .OrderByDescending(x => x.Adet)
                .Take(limit)
                .ToList();
        }

        public int ToplamKeyDownSayisi => Kayitlar.Count(k => k.OlayTuru == "KeyDown");

        public void DosyayaKaydet(string dosyaYolu)
        {
            using (StreamWriter sw = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                sw.WriteLine("==========================================================================");
                sw.WriteLine("YMH219 - EĞİTSEL KLAVYE OLAY KAYDEDİCİ (KEY EVENT LOGGER) RAPORU");
                sw.WriteLine($"Dışa Aktarma Zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sw.WriteLine($"Toplam Olay Sayısı  : {Kayitlar.Count} (KeyDown: {ToplamKeyDownSayisi})");
                sw.WriteLine("==========================================================================");
                sw.WriteLine();

                foreach (var kayit in Kayitlar)
                {
                    sw.WriteLine(kayit.ToString());
                }

                sw.WriteLine();
                sw.WriteLine("--- EN SIK KULLANILAN TUŞ İSTATİSTİKLERİ ---");
                foreach (var ist in EnSikKullanilanTuslariGetir(10))
                {
                    sw.WriteLine($"  {ist.TusAdi,-14} : {ist.Adet} kez");
                }
            }
        }
    }
}
