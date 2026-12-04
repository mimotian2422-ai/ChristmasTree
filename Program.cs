using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ChristmasTree;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new TreeForm());
    }
}

public sealed class TreeForm : Form
{
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 40 };
    private readonly Random rng = new();
    private readonly List<Snow> snow = new();
    private float phase;
    private Point dragStart;
    private bool dragging;

    private record Snow(float X, float Y, float R, float Speed, float Drift);

    public TreeForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(620, 820);
        Location = new Point(Math.Max(0, Screen.PrimaryScreen!.WorkingArea.Right - 655),
                             Math.Max(0, Screen.PrimaryScreen.WorkingArea.Bottom - 850));
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = Color.Magenta;
        TransparencyKey = Color.Magenta;
        DoubleBuffered = true;
        for (int i = 0; i < 85; i++)
            snow.Add(new Snow(rng.Next(Width), rng.Next(Height), rng.Next(1, 4),
                0.8f + (float)rng.NextDouble() * 2.0f, (float)(rng.NextDouble() - .5) * 1.2f));
        timer.Tick += (_, _) => { phase += .08f; Invalidate(); };
        timer.Start();
        MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragStart = e.Location; } };
        MouseMove += (_, e) => { if (dragging) { Location = new Point(Left + e.X - dragStart.X, Top + e.Y - dragStart.Y); } };
        MouseUp += (_, _) => dragging = false;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        MouseClick += (_, e) => { if (e.Button == MouseButtons.Right) Close(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        DrawTree(g);
        DrawSnow(g);
    }

    private void DrawTree(Graphics g)
    {
        // Star glow
        using (var glow = new SolidBrush(Color.FromArgb(45, 255, 205, 75)))
            g.FillEllipse(glow, 235, 0, 150, 145);
        DrawStar(g, 310, 68, 39, 17, Color.FromArgb(255, 255, 226), Color.Gold);

        // Layered evergreen boughs
        PointF[][] layers =
        {
            new[] { new PointF(310,112), new PointF(205,365), new PointF(415,365) },
            new[] { new PointF(310,190), new PointF(155,475), new PointF(465,475) },
            new[] { new PointF(310,290), new PointF(100,590), new PointF(520,590) },
            new[] { new PointF(310,400), new PointF(55,680), new PointF(565,680) }
        };
        Color[] greens = { Color.FromArgb(8,100,48), Color.FromArgb(7,88,42),
                           Color.FromArgb(9,111,51), Color.FromArgb(5,78,37) };
        for (int i = 0; i < layers.Length; i++)
        {
            using var brush = new SolidBrush(greens[i]);
            using var pen = new Pen(Color.FromArgb(255, 22, 135, 69), 3);
            g.FillPolygon(brush, layers[i]);
            g.DrawPolygon(pen, layers[i]);
        }

        // Trunk
        using (var trunk = new SolidBrush(Color.FromArgb(125, 70, 32)))
            g.FillRectangle(trunk, 274, 650, 72, 65);

        // Garlands
        for (int row = 0; row < 4; row++)
        {
            float y = 210 + row * 125;
            float half = 105 + row * 48;
            var pts = new List<PointF>();
            for (int i = 0; i <= 60; i++)
            {
                float t = i / 60f;
                pts.Add(new PointF(310 - half + 2 * half * t,
                    y + 38 * MathF.Sin(t * MathF.PI) + 7 * MathF.Sin(t * 2 * MathF.PI)));
            }
            using var gold = new Pen(Color.FromArgb(245, 207, 103), 5);
            g.DrawCurve(gold, pts.ToArray());
            using var shine = new Pen(Color.FromArgb(180, 255, 244, 185), 1.5f);
            g.DrawCurve(shine, pts.ToArray());
        }

        // Baubles
        Color[] colors = { Color.Crimson, Color.Gold, Color.DeepSkyBlue,
            Color.MediumOrchid, Color.Coral, Color.Ivory };
        for (int row = 0; row < 4; row++)
        {
            int count = 6 + row * 3;
            float spread = 70 + row * 55;
            for (int i = 0; i < count; i++)
            {
                float x = 310 + (float)(rng.NextDouble() * 2 - 1) * spread;
                float y = 225 + row * 112 + rng.Next(-24, 28);
                float r = rng.Next(9, 15);
                using var b = new SolidBrush(colors[rng.Next(colors.Length)]);
                using var p = new Pen(Color.FromArgb(255, 255, 225, 160), 2);
                g.FillEllipse(b, x-r, y-r, r*2, r*2);
                g.DrawEllipse(p, x-r, y-r, r*2, r*2);
                using var shine = new SolidBrush(Color.FromArgb(210, 255, 255, 225));
                g.FillEllipse(shine, x-r*.55f, y-r*.62f, r*.42f, r*.42f);
            }
        }

        // Twinkling mini lights
        Color[] lights = { Color.Red, Color.Gold, Color.Cyan, Color.HotPink, Color.LawnGreen };
        for (int i = 0; i < 62; i++)
        {
            float y = 175 + (i % 5) * 105 + (float)Math.Sin(i * 8.2) * 22;
            float spread = 55 + (i % 5) * 49;
            float x = 310 + (float)Math.Sin(i * 19.3) * spread;
            int alpha = 110 + (int)(145 * (.5 + .5 * Math.Sin(phase * 2 + i)));
            using var glow = new SolidBrush(Color.FromArgb(alpha / 3, lights[i % lights.Length]));
            using var dot = new SolidBrush(Color.FromArgb(alpha, lights[i % lights.Length]));
            g.FillEllipse(glow, x-10, y-10, 20, 20);
            g.FillEllipse(dot, x-4, y-4, 8, 8);
        }

        // Presents
        Gift(g, 85, 710, 112, 82, Color.Firebrick, Color.Gold);
        Gift(g, 190, 735, 120, 68, Color.RoyalBlue, Color.Ivory);
        Gift(g, 322, 720, 118, 82, Color.SeaGreen, Color.Gold);
        Gift(g, 430, 704, 100, 90, Color.DarkOrchid, Color.Ivory);

        using var font = new Font("Georgia", 15, FontStyle.Bold);
        using var text = new SolidBrush(Color.FromArgb(255, 255, 225, 155));
        var sf = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString("MERRY CHRISTMAS", font, text, new RectangleF(0, 795, 620, 22), sf);
    }

    private static void Gift(Graphics g, float x, float y, float w, float h, Color body, Color ribbon)
    {
        using var b = new SolidBrush(body);
        using var r = new SolidBrush(ribbon);
        using var p = new Pen(Color.FromArgb(255, 255, 220, 145), 2);
        g.FillRectangle(b, x, y, w, h); g.DrawRectangle(p, x, y, w, h);
        g.FillRectangle(r, x+w*.43f, y, w*.14f, h);
        g.FillRectangle(r, x, y+h*.4f, w, h*.13f);
        using var bow = new Pen(ribbon, 4);
        g.DrawArc(bow, x+w*.22f, y-19, w*.32f, 28, 180, 180);
        g.DrawArc(bow, x+w*.48f, y-19, w*.32f, 28, 180, 180);
    }

    private static void DrawStar(Graphics g, float cx, float cy, float outer, float inner, Color fill, Color edge)
    {
        var pts = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            float a = -MathF.PI/2 + i*MathF.PI/5;
            float r = i%2 == 0 ? outer : inner;
            pts[i] = new PointF(cx + MathF.Cos(a)*r, cy + MathF.Sin(a)*r);
        }
        using var b = new SolidBrush(fill); using var p = new Pen(edge, 3);
        g.FillPolygon(b, pts); g.DrawPolygon(p, pts);
    }

    private void DrawSnow(Graphics g)
    {
        for (int i = 0; i < snow.Count; i++)
        {
            var s = snow[i];
            float y = s.Y + s.Speed;
            float x = s.X + s.Drift + MathF.Sin((phase + y) * .13f) * .5f;
            if (y > Height + 5) { y = -5; x = rng.Next(Width); }
            snow[i] = s with { X = x, Y = y };
            using var b = new SolidBrush(Color.FromArgb(225, 235, 249, 255));
            g.FillEllipse(b, x-s.R, y-s.R, s.R*2, s.R*2);
        }
    }
}
