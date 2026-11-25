using System;

namespace YMH219_KeyEventLogger.Models
{
    public class TusOlayKaydi
    {
        public DateTime Zaman { get; set; }
        public string OlayTuru { get; set; } = "KeyDown";
        public string TusAdi { get; set; } = "";
        public int TusKodu { get; set; }
        public string Modifikatorler { get; set; } = "Yok";

        public override string ToString()
        {
            return $"[{Zaman:dd.MM.yyyy HH:mm:ss.fff}]  {OlayTuru,-8} | Tuş: {TusAdi,-12} (Kod: {TusKodu,-3}) | Mod: {Modifikatorler}";
        }
    }
}
