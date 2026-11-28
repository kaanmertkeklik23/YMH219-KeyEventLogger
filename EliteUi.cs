using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public static class EliteTheme
    {
        public static readonly Color BgCanvas = Color.FromArgb(10, 14, 23);
        public static readonly Color BgCard = Color.FromArgb(19, 27, 46);
        public static readonly Color BgInput = Color.FromArgb(13, 19, 33);
        public static readonly Color BgRowEven = Color.FromArgb(17, 25, 42);
        public static readonly Color BgRowOdd = Color.FromArgb(22, 32, 52);
        public static readonly Color BorderSubtle = Color.FromArgb(38, 52, 79);
        public static readonly Color BorderFocus = Color.FromArgb(59, 130, 246);
        public static readonly Color TextPrimary = Color.FromArgb(241, 245, 249);
        public static readonly Color TextSecondary = Color.FromArgb(148, 163, 184);
        public static readonly Color AccentBlue = Color.FromArgb(59, 130, 246);
        public static readonly Color AccentIndigo = Color.FromArgb(99, 102, 241);
        public static readonly Color AccentEmerald = Color.FromArgb(16, 185, 129);
        public static readonly Color AccentAmber = Color.FromArgb(245, 158, 11);
        public static readonly Color AccentRose = Color.FromArgb(244, 63, 94);
        public static readonly Color AccentTeal = Color.FromArgb(20, 184, 166);

        public static Font Font(float sizePx, FontStyle style = FontStyle.Regular)
            => new Font("Segoe UI", sizePx, style, GraphicsUnit.Pixel);

        public static Font SemiBold(float sizePx)
            => new Font("Segoe UI Semibold", sizePx, FontStyle.Bold, GraphicsUnit.Pixel);

        public static Font Mono(float sizePx, FontStyle style = FontStyle.Regular)
            => new Font("Consolas", sizePx, style, GraphicsUnit.Pixel);

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0 || bounds.Width <= d || bounds.Height <= d)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class EliteHeaderBar : Panel
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string BadgeText { get; set; } = "● SYSTEM READY";
        public Color AccentColor { get; set; } = EliteTheme.AccentIndigo;

        public EliteHeaderBar()
        {
            Dock = DockStyle.Top;
            Height = 72;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (LinearGradientBrush br = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(14, 20, 34), Color.FromArgb(25, 23, 62), LinearGradientMode.Horizontal))
            {
                g.FillRectangle(br, ClientRectangle);
            }

            using (SolidBrush acc = new SolidBrush(AccentColor))
            {
                g.FillRectangle(acc, 20, 16, 4, 40);
            }

            using (Font fTitle = EliteTheme.SemiBold(19f))
            using (Font fSub = EliteTheme.Font(12.5f))
            {
                TextRenderer.DrawText(g, Title, fTitle, new Rectangle(34, 13, Width - 260, 26), EliteTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, Subtitle, fSub, new Rectangle(34, 40, Width - 260, 20), EliteTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }

            if (!string.IsNullOrEmpty(BadgeText))
            {
                Rectangle badgeRect = new Rectangle(Width - 205, 21, 182, 30);
                using (GraphicsPath path = EliteTheme.RoundedRect(badgeRect, 15))
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(35, AccentColor)))
                using (Pen border = new Pen(Color.FromArgb(140, AccentColor), 1.2f))
                using (Font fBadge = EliteTheme.SemiBold(11.5f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(border, path);
                    TextRenderer.DrawText(g, BadgeText, fBadge, badgeRect, AccentColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            using (Pen bottomPen = new Pen(Color.FromArgb(40, 56, 86), 1f))
            using (Pen glowPen = new Pen(AccentColor, 2f))
            {
                g.DrawLine(bottomPen, 0, Height - 1, Width, Height - 1);
                g.DrawLine(glowPen, 20, Height - 2, 240, Height - 2);
            }
        }
    }

    public class EliteCardPanel : Panel
    {
        public int CornerRadius { get; set; } = 12;
        public Color CardColor { get; set; } = EliteTheme.BgCard;
        public Color BorderColor { get; set; } = EliteTheme.BorderSubtle;
        public Color AccentStripeColor { get; set; } = Color.Transparent;
        public string SectionTitle { get; set; } = "";

        public EliteCardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = EliteTheme.RoundedRect(rect, CornerRadius))
            using (SolidBrush fill = new SolidBrush(CardColor))
            using (Pen border = new Pen(BorderColor, 1.2f))
            {
                g.FillPath(fill, path);
                if (AccentStripeColor != Color.Transparent)
                {
                    using (Pen accentPen = new Pen(AccentStripeColor, 3f))
                    {
                        g.DrawLine(accentPen, CornerRadius, 1, Width - CornerRadius, 1);
                    }
                }
                g.DrawPath(border, path);
            }

            if (!string.IsNullOrEmpty(SectionTitle))
            {
                using (Font fSec = EliteTheme.SemiBold(11f))
                {
                    TextRenderer.DrawText(g, SectionTitle, fSec, new Rectangle(16, 12, Width - 32, 18),
                        EliteTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    public class EliteButton : Button
    {
        public Color ColorTop { get; set; } = EliteTheme.AccentBlue;
        public Color ColorBottom { get; set; } = Color.FromArgb(37, 99, 235);
        public int CornerRadius { get; set; } = 8;

        public EliteButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = EliteTheme.SemiBold(12f);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? EliteTheme.BgCard);

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            Color c1 = Enabled ? ColorTop : Color.FromArgb(38, 49, 68);
            Color c2 = Enabled ? ColorBottom : Color.FromArgb(26, 35, 50);

            using (GraphicsPath path = EliteTheme.RoundedRect(rect, CornerRadius))
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Vertical))
            using (Pen border = new Pen(Enabled ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(30, 255, 255, 255), 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(border, path);
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                rect,
                Enabled ? ForeColor : Color.FromArgb(100, 116, 139),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    public class EliteStatCard : Panel
    {
        public string Title { get; set; } = "BAŞLIK";
        public string Value { get; set; } = "0";
        public string Subtitle { get; set; } = "";
        public Color AccentColor { get; set; } = EliteTheme.AccentBlue;

        public EliteStatCard()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? EliteTheme.BgCanvas);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = EliteTheme.RoundedRect(rect, 10))
            using (SolidBrush fill = new SolidBrush(EliteTheme.BgCard))
            using (Pen border = new Pen(EliteTheme.BorderSubtle, 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            using (SolidBrush accent = new SolidBrush(AccentColor))
            {
                g.FillRectangle(accent, 0, 12, 4, Height - 24);
            }

            using (Font fTitle = EliteTheme.SemiBold(10.5f))
            using (Font fVal = EliteTheme.SemiBold(16.5f))
            using (Font fSub = EliteTheme.Font(11.5f))
            {
                TextRenderer.DrawText(g, Title, fTitle, new Rectangle(14, 7, Width - 22, 16), EliteTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, Value, fVal, new Rectangle(14, 24, Width - 22, 24), EliteTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                if (!string.IsNullOrEmpty(Subtitle))
                {
                    TextRenderer.DrawText(g, Subtitle, fSub, new Rectangle(14, 50, Width - 22, 17), AccentColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }

    public class EliteTextField : Panel
    {
        public TextBox InnerTextBox { get; }
        public Color BorderColor { get; set; } = EliteTheme.BorderSubtle;

        public override string Text
        {
            get => InnerTextBox.Text;
            set => InnerTextBox.Text = value;
        }

        public event EventHandler TextChangedValue
        {
            add => InnerTextBox.TextChanged += value;
            remove => InnerTextBox.TextChanged -= value;
        }

        public EliteTextField(string placeholder = "")
        {
            Height = 34;
            DoubleBuffered = true;
            BackColor = EliteTheme.BgCard;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            InnerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = EliteTheme.BgInput,
                ForeColor = EliteTheme.TextPrimary,
                Font = EliteTheme.Font(13f),
                Location = new Point(10, 8),
                Width = Width - 20,
                PlaceholderText = placeholder
            };
            InnerTextBox.GotFocus += (s, e) => { BorderColor = EliteTheme.BorderFocus; Invalidate(); };
            InnerTextBox.LostFocus += (s, e) => { BorderColor = EliteTheme.BorderSubtle; Invalidate(); };
            Resize += (s, e) =>
            {
                InnerTextBox.Location = new Point(10, (Height - InnerTextBox.PreferredHeight) / 2);
                InnerTextBox.Width = Math.Max(20, Width - 20);
            };
            Controls.Add(InnerTextBox);
        }

        public void Clear() => InnerTextBox.Clear();

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? EliteTheme.BgCard);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = EliteTheme.RoundedRect(rect, 7))
            using (SolidBrush fill = new SolidBrush(EliteTheme.BgInput))
            using (Pen border = new Pen(BorderColor, 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
        }
    }

    public class EliteVirtualList<T> : Panel
    {
        private readonly List<T> _items = new List<T>();
        private int _selectedIndex = -1;
        private int _scrollOffset = 0;

        public int ItemHeight { get; set; } = 36;
        public Action<Graphics, T, Rectangle, int, bool> ItemRenderer { get; set; }

        public IReadOnlyList<T> Items => _items;

        public EliteVirtualList()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            MouseWheel += (s, e) =>
            {
                int visibleCount = Math.Max(1, (Height - 8) / ItemHeight);
                int maxScroll = Math.Max(0, _items.Count - visibleCount);
                if (e.Delta < 0) _scrollOffset = Math.Min(maxScroll, _scrollOffset + 1);
                else if (e.Delta > 0) _scrollOffset = Math.Max(0, _scrollOffset - 1);
                Invalidate();
            };
        }

        public void SetItems(IEnumerable<T> items, bool scrollToBottom = true)
        {
            _items.Clear();
            _items.AddRange(items);
            int visibleCount = Math.Max(1, (Height - 8) / ItemHeight);
            if (scrollToBottom)
                _scrollOffset = Math.Max(0, _items.Count - visibleCount);
            else
                _scrollOffset = 0;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? EliteTheme.BgCard);

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = EliteTheme.RoundedRect(box, 8))
            using (SolidBrush fill = new SolidBrush(EliteTheme.BgInput))
            using (Pen border = new Pen(EliteTheme.BorderSubtle, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            int visibleCount = Math.Max(1, (Height - 8) / ItemHeight);
            int rightPad = _items.Count > visibleCount ? 14 : 6;

            for (int i = 0; i < visibleCount; i++)
            {
                int idx = _scrollOffset + i;
                if (idx >= _items.Count) break;

                Rectangle rowRect = new Rectangle(6, 4 + i * ItemHeight, Width - 6 - rightPad, ItemHeight - 3);
                ItemRenderer?.Invoke(g, _items[idx], rowRect, idx, idx == _selectedIndex);
            }

            if (_items.Count > visibleCount)
            {
                int trackH = Height - 12;
                int thumbH = Math.Max(24, (int)((double)visibleCount / _items.Count * trackH));
                int maxScroll = _items.Count - visibleCount;
                int thumbY = 6 + (int)((double)_scrollOffset / maxScroll * (trackH - thumbH));

                Rectangle thumbRect = new Rectangle(Width - 8, thumbY, 4, thumbH);
                using (GraphicsPath tp = EliteTheme.RoundedRect(thumbRect, 2))
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(71, 85, 105)))
                {
                    g.FillPath(tb, tp);
                }
            }
        }
    }
}
