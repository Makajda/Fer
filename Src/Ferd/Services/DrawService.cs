namespace Ferd.Services;
public partial class DrawService(Mapa mapa, Settings settings) : IDisposable {
    readonly SKFont font = new(SKTypeface.Default, settings.FontSize);
    readonly SKPaint paintGreen = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = settings.Thick, Color = SKColors.Green };
    readonly SKPaint paintBlue = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = settings.Thick, Color = SKColors.Blue };

    readonly SKPaint paintPlace = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Fill, Color = SKColors.Red };
    readonly SKPaint paintName = new() { IsAntialias = true, Style = SKPaintStyle.Fill, StrokeWidth = 1 };
    readonly SKPath path = new();

    SKCanvas canvas = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paintGreen.Dispose();
        paintBlue.Dispose();
        paintPlace.Dispose();
        paintName.Dispose();
        path.Dispose();
    }

    public void Draw(SKCanvas canvas) {
        if (mapa is null) return;//<---------------------------return if long opening
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        foreach (var item in mapa.Places) DrawPlace(item);

        //(float x, float y) = Pol(mapa.Places.First(p => p.Name == "Greenwich"));
        //canvas.DrawCircle(x, y, 1900, paintLine);

        //Arc(mapa.Places.First(p => p.Name == "a2000"), mapa.Places.First(p => p.Name == "a2020"), "noaa");
        //Arc(mapa.Places.First(p => p.Name == "i1975"), mapa.Places.First(p => p.Name == "i2025"), "igrf");
        //Arc(mapa.Places.First(p => p.Name == "w1994"), mapa.Places.First(p => p.Name == "w2025"), "wiki");
        //Arc(mapa.Places.First(p => p.Name == "w1975"), mapa.Places.First(p => p.Name == "w2021"), "all");

        canvas.DrawCircle(Coord(new(-90, 0, "D90")), settings.D90 * settings.Losca, paintBlue);
        //canvas.DrawCircle(Coord(new(0, 0, "D00")), settings.D00 * settings.Losca, paintGreen);

        SKPoint c = Coord(mapa.Places.First(p => p.Name == "Mcenter"));
        SKPoint a = Coord(mapa.Places.First(p => p.Name == "x2001"));
        float radius = Givend.Dist(a, c);
        float ron = settings.Mpole * MathF.PI / 180;
        float x = c.X + radius * MathF.Cos(ron);
        float y = c.Y + radius * MathF.Sin(ron);
        DrawPlace(new(x, y), "mpol");

        float sunra = (sunmin + settings.Season * 1000) * settings.Losca;
        canvas.DrawCircle(x, y, sunra, paintGreen);
        ron = (settings.Day - 6) * MathF.PI / 12;
        x = x + sunra * MathF.Cos(ron);
        y = y + sunra * MathF.Sin(ron);
        DrawPlace(new(x, y), "sun");


        //SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Lima"));
        SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Santiago"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name.StartsWith("Rio")));
        //SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Kolkata"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name.StartsWith("Chennai")));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name.StartsWith("Bogot")));
        //SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Melbourne"));
        //SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Wellington"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "Tokyo"));
        SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "Auckland"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "Sydney"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "Pert"));
        //SKPoint c1 = Coord(mapa.Places.First(p => p.Name == "Moscow"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "Saint Petersburg"));
        //SKPoint c2 = Coord(mapa.Places.First(p => p.Name == "London"));
        canvas.DrawLine(c1, c2, paintGreen);
        float d = Givend.Dist(c1, c2) / settings.Losca;
        canvas.DrawText($"{d:N0}", 100, 100, font, paintName);
    }

    const float sunmin = 9000;
    readonly SKPoint shift = new(900, 500);

    void Arc(Place p1, Place p2, string name) {
        SKPoint m1 = Coord(p1);
        SKPoint m2 = Coord(p2);
        SKPoint mc = new(m1.X + (m2.X - m1.X) / 2, m1.Y + (m2.Y - m1.Y) / 2);

        float norm = settings.Dice * settings.Losca / Givend.Dist(m2, mc);
        SKPoint c = new(mc.X - (m2.Y - mc.Y) * norm, mc.Y + (m2.X - mc.X) * norm);
        canvas.DrawCircle(c, Givend.Dist(m2, c), paintGreen);
        canvas.DrawLine(m1, m2, paintGreen);
        canvas.DrawLine(c, mc, paintGreen);
        DrawPlace(c, name);
    }

    SKPoint Coord(Place item) {
        const float lon = 40008.55f / 360;//1 degree meridian, const float lat = 40075.696f / 360;//1 degree equator
        float p = (90 - item.Latitude) * lon * settings.Losca;
        float ron = item.Longitude * MathF.PI / 180;
        return new(shift.X + p * MathF.Sin(ron), shift.Y + p * MathF.Cos(ron));
    }

    void DrawPlace(Place item) => DrawPlace(Coord(item), item.Name);
    void DrawPlace(SKPoint point, string name) {
        canvas.DrawCircle(point, settings.Radius, paintPlace);
        if (settings.VisibleText)
            canvas.DrawText($"{name}", point.X + settings.Radius + settings.TextIndent, point.Y + settings.Radius, font, paintName);
    }
}
