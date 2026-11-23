using System.Drawing.Drawing2D;

namespace ParkingGarage.Boundary
{
    internal static class Theme
    {
        internal static readonly Color Ink = Color.FromArgb(24, 39, 57);
        internal static readonly Color Muted = Color.FromArgb(94, 111, 126);
        internal static readonly Color Background = Color.FromArgb(245, 247, 249);
        internal static readonly Color Accent = Color.FromArgb(29, 89, 74);

        internal static Label Text(string text, int size, bool bold = false)
        {
            return new Label { Text = text, AutoSize = false, Dock = DockStyle.Fill,
                ForeColor = Ink, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
        }

        internal static Button Button(string text, bool primary = false)
        {
            Button b = new Button { Text = text, Dock = DockStyle.Fill, Height = 48,
                Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Accent : Color.White, ForeColor = primary ? Color.White : Ink,
                Cursor = Cursors.Hand, Margin = new Padding(0, 0, 0, 8) };
            b.FlatAppearance.BorderColor = Color.FromArgb(214, 222, 228);
            b.FlatAppearance.BorderSize = primary ? 0 : 1;
            return b;
        }

        internal static void Configure(Form f, string title, Size size)
        {
            f.Text = title; f.ClientSize = size; f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MaximizeBox = false;
            f.MinimizeBox = false; f.BackColor = Background; f.AutoScaleMode = AutoScaleMode.None;
            f.Font = new Font("Segoe UI", 10); f.ForeColor = Ink;
        }
    }

    internal sealed class GarageArt : System.Windows.Forms.Control
    {
        public GarageArt() { DoubleBuffered = true; BackColor = Color.FromArgb(235, 242, 238); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            int size = Math.Min(94, Math.Min(Width, Height) - 40);
            Rectangle sign = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
            using (SolidBrush b = new SolidBrush(Theme.Accent)) g.FillRectangle(b, sign);
            using (Font font = new Font("Segoe UI", 32, FontStyle.Bold))
                TextRenderer.DrawText(g, "P", font, sign,
                    Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
