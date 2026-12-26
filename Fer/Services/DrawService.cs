namespace Fer.Services;

public partial class DrawService(Mapa mapa, Settings settings, SKBitmap sun, SKBitmap vortex) : IDisposable {
    const float d90 = 20370f;
    const float radius = 2;
    readonly SKFont font = new(SKTypeface.Default, 14);
    readonly SKPaint paint = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, StrokeWidth = 2 };

    SKCanvas canvas = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paint.Dispose();
    }

    public void Draw(SKCanvas canvas) {
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        SKPoint c = Coord(Sights.C) - clip.Location;
        SKPoint point = Poci(settings.Year * MathF.PI / Givend.Era180, c, Givend.Dist(Coord(Sights.A) - clip.Location, c));
        float tn = Dila(Sights.Tn), ts = Dila(Sights.Ts), t = (ts - tn) / 6f;
        paint.Style = SKPaintStyle.Fill; paint.Color = SKColor.FromHsl(120, 100, 95); canvas.DrawCircle(point, ts, paint);
        paint.Color = SKColors.White; canvas.DrawCircle(point, tn, paint);
        paint.Style = SKPaintStyle.Stroke; paint.Color = SKColors.Blue; canvas.DrawCircle(Coord(Sights.C) - clip.Location, d90 * settings.Losca / Givend.CoLosca, paint);
        float size = sun.Width * settings.Losca * 10f / Givend.CoLosca;
        Bitmap(vortex, point, size);
        Bitmap(sun, Poci((settings.Hour - 6f) * MathF.PI / 12f, point, tn + t * (settings.Month > 6 ? settings.Month - 6f : 6f - settings.Month)), size * 2f);
        paint.Style = SKPaintStyle.Fill;
        foreach (var item in mapa.Places.Where(n => n.Population >= settings.Population || n.IsAdop)) DrawPlace(item);

        SKPoint Poci(float value, SKPoint c, float dist) => new(c.X + dist * MathF.Cos(value), c.Y + dist * MathF.Sin(value));
        void Bitmap(SKBitmap bitmap, SKPoint point, float size) =>
            canvas.DrawBitmap(bitmap, new SKRect(point.X - size, point.Y - size, point.X + size, point.Y + size), SKSamplingOptions.Default);
    }

    void DrawPlace(Place item) {
        (SKRect rect, SKPoint point) = Measures(item);
        if (clip.IntersectsWith(rect)) {
            point -= clip.Location;
            paint.Color = SKColors.Fuchsia;
            canvas.DrawCircle(point, radius, paint);
            if (settings.VisibleText) {
                paint.Color = SKColors.Black;
                canvas.DrawText($"{item.Name}", point.X + radius, point.Y + radius, SKTextAlign.Center, font, paint);
            }
        }
    }
}
