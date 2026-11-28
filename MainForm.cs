using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using YMH219_KeyEventLogger.Models;
using YMH219_KeyEventLogger.Services;

namespace YMH219_KeyEventLogger
{
    public class MainForm : Form
    {
        private readonly OlayKayitYoneticisi _yonetici = new OlayKayitYoneticisi();
        private EliteHeaderBar _header;
        private EliteStatCard _statDurum;
        private EliteStatCard _statToplamOlay;
        private EliteStatCard _statKeyDown;
        private EliteButton _btnBaslat;
        private EliteButton _btnDurdur;
        private EliteButton _btnTemizle;
        private EliteButton _btnKaydet;
        private EliteTextField _txtDenemeAlani;
        private EliteVirtualList<TusOlayKaydi> _lstOlaylar;
        private EliteVirtualList<(string TusAdi, int Adet)> _lstIstatistik;
        private EliteTextField _txtSaatBaslangic;
        private EliteTextField _txtSaatBitis;
        private EliteTextField _txtTusFiltre;
        private Label _lblAltBilgi;
        private List<TusOlayKaydi> _gosterilenOlaylar = new List<TusOlayKaydi>();
        private List<(string TusAdi, int Adet)> _enSikTuslar = new List<(string TusAdi, int Adet)>();

        public MainForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            InitializeComponents();

            KeyDown += MainForm_KeyDown;
            KeyUp += MainForm_KeyUp;
        }

        private void InitializeComponents()
        {
            Text = "YMH219 — KeyTelemetry Studio | Eğitsel Klavye Olay Analizörü";
            ClientSize = new Size(1060, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = EliteTheme.BgCanvas;
            ForeColor = EliteTheme.TextPrimary;
            Font = EliteTheme.Font(13f);

            _header = new EliteHeaderBar
            {
                Title = "KEYTELEMETRY STUDIO  —  Eğitsel Klavye Olay Yakalayıcı & Frekans Analizi",
                Subtitle = "KeyDown & KeyUp Olayları  •  Milisaniye Zaman Damgası  •  Frekans İstatistiği & .TXT Raporlama",
                BadgeText = "● KAYIT DURDURULDU",
                AccentColor = EliteTheme.AccentRose
            };

            // Üst KPI Kartları ve Kontrol Butonları
            _statDurum = new EliteStatCard
            {
                Location = new Point(20, 84),
                Size = new Size(295, 72),
                Title = "KAYIT DURUM GÖSTERGESİ",
                Value = "● DURDURULDU",
                Subtitle = "Yalnızca pencere odaktayken dinler",
                AccentColor = EliteTheme.AccentRose
            };

            _statToplamOlay = new EliteStatCard
            {
                Location = new Point(329, 84),
                Size = new Size(220, 72),
                Title = "TOPLAM OLAY (DOWN+UP)",
                Value = "0 Olay",
                Subtitle = "Filtrelenen: 0 olay",
                AccentColor = EliteTheme.AccentBlue
            };

            _statKeyDown = new EliteStatCard
            {
                Location = new Point(563, 84),
                Size = new Size(220, 72),
                Title = "TUŞ BASIMI (KEYDOWN)",
                Value = "0 Basım",
                Subtitle = "Frekans Analizi Aktif",
                AccentColor = EliteTheme.AccentIndigo
            };

            // Sağ Üst Aksiyon Kartı
            EliteCardPanel pnlAksiyon = new EliteCardPanel
            {
                Location = new Point(797, 84),
                Size = new Size(243, 72)
            };

            _btnBaslat = new EliteButton
            {
                Text = "● Başlat",
                Location = new Point(10, 8),
                Size = new Size(108, 26),
                ColorTop = EliteTheme.AccentEmerald,
                ColorBottom = Color.FromArgb(5, 150, 105)
            };
            _btnBaslat.Click += (s, e) => KayitDurumuDegistir(true);

            _btnDurdur = new EliteButton
            {
                Text = "■ Durdur",
                Location = new Point(125, 8),
                Size = new Size(108, 26),
                ColorTop = EliteTheme.AccentRose,
                ColorBottom = Color.FromArgb(225, 29, 72),
                Enabled = false
            };
            _btnDurdur.Click += (s, e) => KayitDurumuDegistir(false);

            _btnTemizle = new EliteButton
            {
                Text = "Temizle",
                Location = new Point(10, 38),
                Size = new Size(92, 26),
                ColorTop = Color.FromArgb(71, 85, 105),
                ColorBottom = Color.FromArgb(51, 65, 85)
            };
            _btnTemizle.Click += (s, e) => KayitlariTemizle();

            _btnKaydet = new EliteButton
            {
                Text = ".TXT Kaydet",
                Location = new Point(109, 38),
                Size = new Size(124, 26),
                ColorTop = EliteTheme.AccentBlue,
                ColorBottom = Color.FromArgb(37, 99, 235)
            };
            _btnKaydet.Click += (s, e) => DosyayaKaydet();

            pnlAksiyon.Controls.AddRange(new Control[] { _btnBaslat, _btnDurdur, _btnTemizle, _btnKaydet });

            // Orta Kart: Test Yazı Alanı ve Koyu Tema Filtreleme (Sıfır beyaz DateTimePicker!)
            EliteCardPanel pnlFiltre = new EliteCardPanel
            {
                Location = new Point(20, 168),
                Size = new Size(1020, 78),
                AccentStripeColor = EliteTheme.AccentBlue,
                SectionTitle = "CANLI TEST YAZI ALANI  &  SAAT ARALIĞI / TUŞ FİLTRESİ"
            };

            _txtDenemeAlani = new EliteTextField("Pencere aktifken buraya yazarak tuş olaylarını test edin...")
            {
                Location = new Point(16, 36),
                Size = new Size(440, 34)
            };

            _txtSaatBaslangic = new EliteTextField("00:00:00")
            {
                Location = new Point(474, 36),
                Size = new Size(96, 34),
                Text = "00:00:00"
            };
            _txtSaatBaslangic.TextChangedValue += (s, e) => EkraniGuncelle();

            _txtSaatBitis = new EliteTextField("23:59:59")
            {
                Location = new Point(578, 36),
                Size = new Size(96, 34),
                Text = "23:59:59"
            };
            _txtSaatBitis.TextChangedValue += (s, e) => EkraniGuncelle();

            _txtTusFiltre = new EliteTextField("Tuş filtrele (ör: Space)")
            {
                Location = new Point(684, 36),
                Size = new Size(216, 34)
            };
            _txtTusFiltre.TextChangedValue += (s, e) => EkraniGuncelle();

            EliteButton btnFiltreSifirla = new EliteButton
            {
                Text = "Sıfırla",
                Location = new Point(910, 36),
                Size = new Size(94, 34),
                ColorTop = Color.FromArgb(71, 85, 105),
                ColorBottom = Color.FromArgb(51, 65, 85)
            };
            btnFiltreSifirla.Click += (s, e) =>
            {
                _txtSaatBaslangic.Text = "00:00:00";
                _txtSaatBitis.Text = "23:59:59";
                _txtTusFiltre.Clear();
                EkraniGuncelle();
            };

            pnlFiltre.Controls.AddRange(new Control[]
            {
                _txtDenemeAlani, _txtSaatBaslangic, _txtSaatBitis, _txtTusFiltre, btnFiltreSifirla
            });

            // Sol Alt Kart: Özel Çizimli Olay Akışı (Sıfır beyaz scrollbar!)
            EliteCardPanel pnlListe = new EliteCardPanel
            {
                Location = new Point(20, 258),
                Size = new Size(675, 376),
                AccentStripeColor = EliteTheme.AccentEmerald,
                SectionTitle = "YAKALANAN KLAVYE OLAY AKIŞI (ZAMAN DAMGASI  •  OLAY TÜRÜ  •  TUŞ ADI  •  SANAL KOD  •  MODİFİKATÖR)"
            };

            _lstOlaylar = new EliteVirtualList<TusOlayKaydi>
            {
                Location = new Point(16, 38),
                Size = new Size(643, 322),
                ItemHeight = 32,
                ItemRenderer = RenderOlayRow
            };

            pnlListe.Controls.Add(_lstOlaylar);

            // Sağ Alt Kart: Görsel Barlı Tuş Frekans İstatistiği
            EliteCardPanel pnlIstatistik = new EliteCardPanel
            {
                Location = new Point(710, 258),
                Size = new Size(330, 376),
                AccentStripeColor = EliteTheme.AccentAmber,
                SectionTitle = "EN SIK KULLANILAN TUŞLAR (FREKANS)"
            };

            _lstIstatistik = new EliteVirtualList<(string TusAdi, int Adet)>
            {
                Location = new Point(16, 38),
                Size = new Size(298, 322),
                ItemHeight = 38,
                ItemRenderer = RenderIstatistikRow
            };

            pnlIstatistik.Controls.Add(_lstIstatistik);

            // Alt Durum Çubuğu
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(14, 20, 34)
            };
            _lblAltBilgi = new Label
            {
                Text = "Güvenlik Sınırı: Uygulama yalnızca kendi penceresi odaktayken olay yakalar (Global hook içermez).",
                Location = new Point(20, 7),
                Size = new Size(1020, 18),
                Font = EliteTheme.Mono(12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248)
            };
            pnlAlt.Controls.Add(_lblAltBilgi);

            Controls.AddRange(new Control[] { _header, _statDurum, _statToplamOlay, _statKeyDown, pnlAksiyon, pnlFiltre, pnlListe, pnlIstatistik, pnlAlt });
        }

        private void RenderOlayRow(Graphics g, TusOlayKaydi k, Rectangle row, int index, bool secili)
        {
            Color rowBg = (index % 2 == 0) ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd;
            using (SolidBrush b = new SolidBrush(rowBg))
            {
                g.FillRectangle(b, row);
            }

            bool isDown = k.OlayTuru == "KeyDown";
            Color badgeCol = isDown ? EliteTheme.AccentEmerald : EliteTheme.AccentAmber;
            Rectangle badgeRect = new Rectangle(row.X + 110, row.Y + 5, 72, 18);
            using (GraphicsPath path = EliteTheme.RoundedRect(badgeRect, 4))
            using (SolidBrush bb = new SolidBrush(badgeCol))
            using (Font fBadge = EliteTheme.Mono(10.5f, FontStyle.Bold))
            {
                g.FillPath(bb, path);
                TextRenderer.DrawText(g, k.OlayTuru.ToUpper(), fBadge, badgeRect, Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            using (Font fMono = EliteTheme.Mono(11.5f))
            using (Font fBold = EliteTheme.Mono(12f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, k.Zaman.ToString("HH:mm:ss.fff"), fMono, new Rectangle(row.X + 8, row.Y, 100, row.Height),
                    EliteTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                TextRenderer.DrawText(g, $"Tuş: {k.TusAdi}", fBold, new Rectangle(row.X + 194, row.Y, 130, row.Height),
                    EliteTheme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                TextRenderer.DrawText(g, $"VK_CODE: {k.TusKodu,-3}  •  Mod: {k.Modifikatorler}", fMono,
                    new Rectangle(row.X + 332, row.Y, row.Width - 338, row.Height),
                    Color.FromArgb(125, 211, 252), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private void RenderIstatistikRow(Graphics g, (string TusAdi, int Adet) item, Rectangle row, int index, bool secili)
        {
            int maxAdet = _enSikTuslar.Count > 0 ? Math.Max(1, _enSikTuslar[0].Adet) : 1;
            using (SolidBrush bg = new SolidBrush(index % 2 == 0 ? EliteTheme.BgRowEven : EliteTheme.BgRowOdd))
            {
                g.FillRectangle(bg, row);
            }

            int barMaxW = row.Width - 16;
            int barW = Math.Max(12, (int)((double)item.Adet / maxAdet * barMaxW));
            Rectangle barRect = new Rectangle(row.X + 8, row.Bottom - 7, barW, 4);
            using (LinearGradientBrush barBr = new LinearGradientBrush(barRect, EliteTheme.AccentBlue, EliteTheme.AccentEmerald, LinearGradientMode.Horizontal))
            {
                g.FillRectangle(barBr, barRect);
            }

            using (Font fKey = EliteTheme.SemiBold(12.5f))
            using (Font fCount = EliteTheme.Mono(12f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"#{index + 1}   {item.TusAdi}", fKey, new Rectangle(row.X + 8, row.Y + 3, 180, 22),
                    EliteTheme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, $"{item.Adet} kez", fCount, new Rectangle(row.Right - 80, row.Y + 3, 72, 22),
                    EliteTheme.AccentAmber, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private void KayitDurumuDegistir(bool aktif)
        {
            _yonetici.KayitAktif = aktif;
            _btnBaslat.Enabled = !aktif;
            _btnDurdur.Enabled = aktif;
            _btnBaslat.Invalidate();
            _btnDurdur.Invalidate();

            if (aktif)
            {
                _statDurum.Value = "● AKTİF (DİNLENİYOR)";
                _statDurum.AccentColor = EliteTheme.AccentEmerald;
                _statDurum.Subtitle = "Klavye olayları canlı yakalanıyor";
                _header.BadgeText = "● RECORDING ACTIVE";
                _header.AccentColor = EliteTheme.AccentEmerald;
                _lblAltBilgi.Text = $"[{DateTime.Now:HH:mm:ss}]  Klavye olay kaydı başlatıldı. Pencere odaktayken basılan tuşlar kaydediliyor.";
                _txtDenemeAlani.InnerTextBox.Focus();
            }
            else
            {
                _statDurum.Value = "● DURDURULDU";
                _statDurum.AccentColor = EliteTheme.AccentRose;
                _statDurum.Subtitle = "Dinleme pasif durumda";
                _header.BadgeText = "● RECORDING PAUSED";
                _header.AccentColor = EliteTheme.AccentRose;
                _lblAltBilgi.Text = $"[{DateTime.Now:HH:mm:ss}]  Klavye olay kaydı durduruldu.";
            }
            _statDurum.Invalidate();
            _header.Invalidate();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_yonetici.KayitAktif) return;
            _yonetici.OlayEkle("KeyDown", e.KeyCode.ToString(), e.KeyValue, e.Modifiers.ToString());
            EkraniGuncelle();
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (!_yonetici.KayitAktif) return;
            _yonetici.OlayEkle("KeyUp", e.KeyCode.ToString(), e.KeyValue, e.Modifiers.ToString());
            EkraniGuncelle();
        }

        private void KayitlariTemizle()
        {
            _yonetici.Temizle();
            _txtDenemeAlani.Clear();
            EkraniGuncelle();
            _lblAltBilgi.Text = $"[{DateTime.Now:HH:mm:ss}]  Tüm ekran kayıtları ve istatistikler temizlendi.";
        }

        private void DosyayaKaydet()
        {
            if (_yonetici.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek klavye olayı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"KeyEventLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _yonetici.DosyayaKaydet(sfd.FileName);
                        _lblAltBilgi.Text = $"[{DateTime.Now:HH:mm:ss}]  Kayıtlar başarıyla dosyaya aktarıldı: {Path.GetFileName(sfd.FileName)}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EkraniGuncelle()
        {
            TimeSpan tBas = TimeSpan.TryParse(_txtSaatBaslangic.Text, out var b1) ? b1 : TimeSpan.Zero;
            TimeSpan tBit = TimeSpan.TryParse(_txtSaatBitis.Text, out var b2) ? b2 : new TimeSpan(23, 59, 59);
            DateTime bas = DateTime.Today.Add(tBas);
            DateTime bit = DateTime.Today.Add(tBit);

            _gosterilenOlaylar = _yonetici.Filtrele(bas, bit, _txtTusFiltre.Text);
            _enSikTuslar = _yonetici.EnSikKullanilanTuslariGetir(8);

            _lstOlaylar.SetItems(_gosterilenOlaylar, true);
            _lstIstatistik.SetItems(_enSikTuslar, false);

            _statToplamOlay.Value = $"{_yonetici.Kayitlar.Count} Olay";
            _statToplamOlay.Subtitle = $"Filtrelenen: {_gosterilenOlaylar.Count} olay";
            _statToplamOlay.Invalidate();

            _statKeyDown.Value = $"{_yonetici.ToplamKeyDownSayisi} Basım";
            _statKeyDown.Subtitle = _enSikTuslar.Count > 0 ? $"En Sık: {_enSikTuslar[0].TusAdi} ({_enSikTuslar[0].Adet}x)" : "Veri bekleniyor";
            _statKeyDown.Invalidate();
        }

        public void CaptureScreenshots(string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            Show();

            KayitDurumuDegistir(true);
            _txtDenemeAlani.Text = "Fırat Üniversitesi NTP Projesi";
            string[] ornekTuslar = { "F", "I", "R", "A", "T", "Space", "N", "T", "P", "Space", "N", "T", "P", "Space", "Return" };
            int[] kodlar = { 70, 73, 82, 65, 84, 32, 78, 84, 80, 32, 78, 84, 80, 32, 13 };
            DateTime t = DateTime.Now.AddSeconds(-15);
            for (int i = 0; i < ornekTuslar.Length; i++)
            {
                string mod = (i == 0 || i >= 6) ? "Shift" : "None";
                _yonetici.OlayEkle("KeyDown", ornekTuslar[i], kodlar[i], mod, t.AddMilliseconds(i * 420));
                _yonetici.OlayEkle("KeyUp", ornekTuslar[i], kodlar[i], "None", t.AddMilliseconds(i * 420 + 110));
            }
            EkraniGuncelle();
            Application.DoEvents();

            using (Bitmap bmp1 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp1, new Rectangle(0, 0, Width, Height));
                bmp1.Save(Path.Combine(outputDir, "ekran1.png"), ImageFormat.Png);
            }

            KayitDurumuDegistir(false);
            _txtTusFiltre.Text = "Space";
            EkraniGuncelle();
            _lblAltBilgi.Text = $"[{DateTime.Now:HH:mm:ss}]  Kayıtlar 'Space' tuşuna göre filtrelendi ve KeyEventLog.txt olarak dışa aktarıldı.";
            Application.DoEvents();

            using (Bitmap bmp2 = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp2, new Rectangle(0, 0, Width, Height));
                bmp2.Save(Path.Combine(outputDir, "ekran2.png"), ImageFormat.Png);
            }
        }
    }
}
