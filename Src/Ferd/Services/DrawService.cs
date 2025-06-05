namespace Ferd.Services;
public partial class DrawService(Mapa mapa, SKBitmap sun, SKBitmap vortex, Settings settings) : IDisposable {
    const float d90 = 20370f;
    const float thickline = 2;
    readonly SKColor tropicColor = SKColor.FromHsl(120, 100, 95);
    readonly SKFont font = new(SKTypeface.Default, 10);
    readonly SKPaint paint = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round };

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

        SKPoint c = Coord(Sights.C);
        SKPoint point = Poci(settings.Mpole * MathF.PI / Givend.Era180, c, Givend.Dist(Coord(Sights.A), c));
        float tn = Dila(Sights.Tn), ts = Dila(Sights.Ts), t = (ts - tn) / 6f;
        paint.Style = SKPaintStyle.Fill; paint.Color = tropicColor; canvas.DrawCircle(point, ts, paint);
        paint.Color = SKColors.White; canvas.DrawCircle(point, tn, paint);
        paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = thickline; paint.Color = SKColors.Blue; canvas.DrawCircle(Coord(-90, 0), d90 * settings.Losca, paint);
        float size = sun.Width * settings.Losca * 10;
        Bitmap(vortex, point, size);
        Bitmap(sun, Poci((settings.Hour - 6) * MathF.PI / 12, point, tn + t * (settings.Month > 6 ? settings.Month - 6 : 6 - settings.Month)), size * 2f);
        paint.Style = SKPaintStyle.Fill;
        foreach (var item in mapa.Places) if (item.Population >= settings.Population || item.IsAdop) DrawPlace(item);
    }

    SKPoint Poci(float value, SKPoint c, float radius) => new(c.X + radius * MathF.Cos(value), c.Y + radius * MathF.Sin(value));
    void Bitmap(SKBitmap bitmap, SKPoint point, float size) => canvas.DrawBitmap(bitmap, new SKRect(point.X - size, point.Y - size, point.X + size, point.Y + size));

    SKPoint Coord(Place item) => Coord(item.Latitude, item.Longitude);
    SKPoint Coord(float latitude, float longitude) {
        SKPoint shift = new(900, 500);
        float dist = Dila(latitude);
        float ron = longitude * MathF.PI / 180;
        return new(shift.X + dist * MathF.Sin(ron), shift.Y + dist * MathF.Cos(ron));
    }

    float Dila(float latitude) {
        const float lon = 40008.55f / 360;//1 degree meridian, const float lat = 40075.696f / 360;//1 degree equator
        return (90 - latitude) * lon * settings.Losca;
    }

    void DrawPlace(Place item) => DrawPlace(Coord(item), item.Name);//$"{item.Name}{item.Latitude:N0}*{item.Longitude:N0}"
    void DrawPlace(SKPoint point, string name) {
        const float Radius = 2;
        paint.Color = SKColors.Red;
        canvas.DrawCircle(point, Radius, paint);
        if (settings.VisibleText) {
            paint.Color = SKColors.Black;
            canvas.DrawText($"{name}", point.X + Radius, point.Y + Radius, font, paint);
        }
    }
}
