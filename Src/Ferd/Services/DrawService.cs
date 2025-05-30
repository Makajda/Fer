namespace Ferd.Services;
public partial class DrawService(Mapa mapa, Settings settings) : IDisposable {
    readonly SKFont font = new(SKTypeface.Default, settings.FontSize);
    readonly SKPaint paintLine = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = settings.Thick, Color = SKColors.Red };
    readonly SKPaint paintPlace = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Fill, Color = SKColors.Red };
    readonly SKPaint paintName = new() { IsAntialias = true, Style = SKPaintStyle.Fill, StrokeWidth = 1 };
    readonly SKPath path = new();

    SKCanvas canvas = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paintLine.Dispose();
        paintPlace.Dispose();
        paintName.Dispose();
        path.Dispose();
    }

    public void Draw(SKCanvas canvas) {
        if (mapa is null) return;//<---------------------------return if long opening
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        foreach (var item in mapa.Places) DrawPlace(Pol(item), item.Name);

        //(float x, float y) = Pol(mapa.Places.First(p => p.Name == "Greenwich"));
        //canvas.DrawCircle(x, y, 1900, paintLine);

        //Arc(mapa.Places.First(p => p.Name == "2000"), mapa.Places.First(p => p.Name == "2020"), "noaa");
        //Arc(mapa.Places.First(p => p.Name == "1975"), mapa.Places.First(p => p.Name == "2025"), "igrf");
        Arc(mapa.Places.First(p => p.Name == "1973"), mapa.Places.First(p => p.Name == "2025"), "wiki");
    }

    void Arc(Place p1, Place p2, string name) {
        SKPoint m1 = Pol(p1);
        SKPoint m2 = Pol(p2);
        SKPoint mc = new(m1.X + (m2.X - m1.X) / 2, m1.Y + (m2.Y - m1.Y) / 2);

        float norm = settings.Dice * settings.Losca / Givend.Dist(m2, mc);
        SKPoint c = new(mc.X - (m2.Y - mc.Y) * norm, mc.Y + (m2.X - mc.X) * norm);
        canvas.DrawCircle(c, Givend.Dist(m2, c), paintLine);
        canvas.DrawLine(m1, m2, paintLine);
        canvas.DrawLine(c, mc, paintLine);
        DrawPlace(c, name);
    }

    SKPoint Pol(Place item) {
        //const float lat = 40075.696f / 360;//1 degree equator
        const float lon = 40008.55f / 360;//1 degree meridian
        const float shiftx = 900;
        const float shifty = 500;

        float p = (90 - item.Latitude) * lon;
        float ron = item.Longitude * MathF.PI / 180;
        return new(item.Longitude >= 0
            ? shiftx + settings.Losca * p * MathF.Sin(ron)
            : shiftx - settings.Losca * p * MathF.Sin(-ron), shifty + settings.Losca * p * MathF.Cos(ron));
    }

    void DrawPlace(SKPoint point, string name) {
        canvas.DrawCircle(point, settings.Radius, paintPlace);
        //canvas.DrawText($"{item.Name} {item.Latitude:N0} {item.Longitude:N0}", x + settings.Radius + settings.TextIndent, y + settings.Radius, font, paintName);
        canvas.DrawText($"{name}", point.X + settings.Radius + settings.TextIndent, point.Y + settings.Radius, font, paintName);
    }
}
