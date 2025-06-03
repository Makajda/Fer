namespace Ferd.Services;
public partial class DrawService(Mapa mapa, SKBitmap sun, SKBitmap vortex, Settings settings) : IDisposable {
    const float d90 = 20370f;
    const float thickline = 2;

    readonly SKFont font = new(SKTypeface.Default, 10);
    readonly SKPaint paintWhite = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Fill, StrokeWidth = thickline, Color = SKColors.White };
    readonly SKPaint paintTropic = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Fill, StrokeWidth = thickline, Color = SKColor.FromHsv(105, 3, 100) };

    readonly SKPaint paintGreen = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = thickline, Color = SKColors.Green };
    readonly SKPaint paintBlue = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = thickline, Color = SKColors.Blue };

    readonly SKPaint paintPlace = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Fill, Color = SKColors.Red };
    readonly SKPaint paintName = new() { IsAntialias = true, Style = SKPaintStyle.Fill, StrokeWidth = 1 };
    readonly SKPath path = new();

    SKCanvas canvas = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paintWhite.Dispose();
        paintTropic.Dispose();
        paintGreen.Dispose();
        paintBlue.Dispose();
        paintPlace.Dispose();
        paintName.Dispose();
        path.Dispose();
    }

    public void Draw(SKCanvas canvas) {
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        SKPoint c = Coord(mapa.Places.First(p => p.Name == "-90,0"));//todo:fix
        SKPoint a = Coord(mapa.Places.First(p => p.Name == "exp"));//todo:fix
        SKPoint point = Poci(settings.Mpole * MathF.PI / 180, c, Givend.Dist(a, c));
        float t1 = Dila(23.4377766f), t2 = Dila(-23.4377766f), t = (t2 - t1) / 6f;
        canvas.DrawCircle(point, t2, paintTropic);
        canvas.DrawCircle(point, t1, paintWhite);
        canvas.DrawCircle(Coord(-90, 0), d90 * settings.Losca, paintBlue);
        float size = sun.Width * settings.Losca * 10;
        Bitmap(vortex, point, size);
        Bitmap(sun, Poci((settings.Hour - 6) * MathF.PI / 12, point, t1 + t * (settings.Month > 6 ? settings.Month - 6 : 6 - settings.Month)), size * 2f);
        foreach (var item in mapa.Places) DrawPlace(item);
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
        canvas.DrawCircle(point, Radius, paintPlace);
        if (settings.VisibleText)
            canvas.DrawText($"{name}", point.X + Radius, point.Y + Radius, font, paintName);
    }
}


//todo:Arc(mapa.Places.First(p => p.Name == "a2000"), mapa.Places.First(p => p.Name == "a2020"), "noaa");
//Arc(mapa.Places.First(p => p.Name == "i1975"), mapa.Places.First(p => p.Name == "i2025"), "igrf");
//Arc(mapa.Places.First(p => p.Name == "w1994"), mapa.Places.First(p => p.Name == "w2025"), "wiki");
//Arc(mapa.Places.First(p => p.Name == "w1975"), mapa.Places.First(p => p.Name == "w2021"), "all");
//canvas.DrawCircle(Coord(new(0, 0, "D00")), settings.D00 * settings.Losca, paintGreen);
//void Arc(Place p1, Place p2, string name) {
//    SKPoint m1 = Coord(p1);
//    SKPoint m2 = Coord(p2);
//    SKPoint mc = new(m1.X + (m2.X - m1.X) / 2, m1.Y + (m2.Y - m1.Y) / 2);

//    float norm = settings.Dice * settings.Losca / Givend.Dist(m2, mc);
//    SKPoint c = new(mc.X - (m2.Y - mc.Y) * norm, mc.Y + (m2.X - mc.X) * norm);
//    canvas.DrawCircle(c, Givend.Dist(m2, c), paintGreen);
//    canvas.DrawLine(m1, m2, paintGreen);
//    canvas.DrawLine(c, mc, paintGreen);
//    DrawPlace(c, name);
//}
