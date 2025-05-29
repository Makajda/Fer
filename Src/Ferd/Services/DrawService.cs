namespace Ferd.Services;
public partial class DrawService(Mapa mapa, Settings settings) : IDisposable {
    readonly SKFont font = new(SKTypeface.Default, settings.FontSize);
    readonly SKPaint paintLine = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, Style = SKPaintStyle.Stroke, StrokeWidth = 1, Color = SKColors.Red };
    readonly SKPaint paintName = new() { IsAntialias = true, Style = SKPaintStyle.Fill, StrokeWidth = 1 };
    readonly SKPath path = new();

    SKCanvas canvas = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paintLine.Dispose();
        paintName.Dispose();
        path.Dispose();
    }

    public void Draw(SKCanvas canvas) {
        if (mapa is null) return;//<---------------------------return if long opening
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        PlaceShape(new() { Name = "NPol", Latitude = 90, Longitude = 0 });
        PlaceShape(new() { Name = "Eq", Latitude = 0, Longitude = 0 });
        PlaceShape(new() { Name = "Greenland", Latitude = 72.5f, Longitude = -40.5f });
        PlaceShape(new() { Name = "Perl Harbor", Latitude = 21.4f, Longitude = -158f });
        PlaceShape(new() { Name = "San Francisco", Latitude = 37.5f, Longitude = -122.5f });
        PlaceShape(new() { Name = "Alaska", Latitude = 62, Longitude = -136 });
        PlaceShape(new() { Name = "Kamchatka", Latitude = 55, Longitude = 160 });
        PlaceShape(new() { Name = "Bering", Latitude = 66, Longitude = 168.8f });
        PlaceShape(new() { Name = "Ellice River", Latitude = 68, Longitude = -103.4f });
        PlaceShape(new() { Name = "Melbrun", Latitude = -37.8136f, Longitude = -144.9631f });

        PlaceShape(new(70.5f, -96.2f, "1900"));
        PlaceShape(new(71.8f, -98, "25"));
        PlaceShape(new(74.6f, -100.8f, "50"));
        PlaceShape(new(74, 42, -94, -54, "62"));
        PlaceShape(new(76.2f, -100.7f, "75"));
        PlaceShape(new(78, 18, -104, 0, "94"));
        PlaceShape(new(81, -109.7f, "00"));
        PlaceShape(new(81, 18, -110, -48, "01"));
        PlaceShape(new(82, 42, -114, -24, "05"));
        PlaceShape(new(85, -132.6f, "10"));
        PlaceShape(new(85.9f, -147, "12"));
        PlaceShape(new(85.9f, -148, "13"));
        PlaceShape(new(86.494f, -162.867f, "20"));
        PlaceShape(new(86.4f, 156.786f, "21"));
        PlaceShape(new(85.6f, 139.27f, "25"));
        PlaceShape(new(84.72f, 126.07f, "30"));
        //PlaceShape(new() { Name = "Mc", Latitude = -23.5475f, Longitude = -46.63611f });
        //foreach (var item in mapa.Places.Where(n => n.Name.Contains("Pau") || n.Name.Contains("Mex") || n.Name.Contains("Mos"))) PlaceShape(item);
        foreach (var item in mapa.Places) PlaceShape(item);

        Place p1 = new(74, 42, -94, -54, "62");
        Place p2 = new(84.72f, 126.07f, "30");
        (float mx1, float my1, float _) = Pol(p1.Latitude, p1.Longitude);
        (float mx2, float my2, float _) = Pol(p2.Latitude, p2.Longitude);
        float cx = mx1 + (mx2 - mx1) / 2;
        float cy = my1 + (my2 - my1) / 2;
        //canvas.DrawCircle(cx, cy, settings.Radius, paintLine);
        //canvas.DrawCircle(cx, cy, (mx2 - mx1) / 2, paintLine);
        //canvas.DrawLine(mx1, my1, mx2, my2, paintLine);

        float dist = MathF.Sqrt((mx2 - cx) * (mx2 - cx) + (my2 - cy) * (my2 - cy));

        float d = k * 4233;
        float vx = (mx2 - cx) / dist * d, vy = (my2 - cy) / dist * d;

        float x = cx - vy, y = cy + vx;
        canvas.DrawCircle(x, y, (mx2 - mx1) / 2 + k * 3250, paintLine);
        //canvas.DrawLine(x, y, cx, cy, paintLine);
        //canvas.DrawCircle(x, y, settings.Radius, paintLine);
        //canvas.DrawText("с", x + settings.TextIndent, y + settings.Radius, font, paintName);
    }

    const float k = 0.04f;
    //const float k = 0.3f;//polus
    //const float k = 0.018f;//melbrun

    void PlaceShape(Place item) {
        (float x, float y, float p) = Pol(item.Latitude, item.Longitude);
        canvas.DrawCircle(x, y, settings.Radius, paintLine);
        //canvas.DrawText($"{item.Name} {item.Latitude:N0} {item.Longitude:N0} {p:N0}", x + settings.Radius + settings.TextIndent, y + settings.Radius / 2, font, paintName);
        canvas.DrawText($"{item.Name}", x + settings.Radius + settings.TextIndent, y + settings.Radius, font, paintName);
    }

    (float, float, float) Pol(float latitude, float longitude) {
        const float lon = 40008.55f / 360;//1 degree meridian
        //const float lat = 40075.696f / 360;//1 degree equator
        const float x0 = 900;
        const float y0 = 500;

        float x, y, p = (90 - latitude) * lon;
        if (longitude >= 0) {
            x = x0 + k * p * MathF.Sin(longitude * MathF.PI / 180);
            y = y0 + k * p * MathF.Cos(longitude * MathF.PI / 180);
        }
        else {
            x = x0 - k * p * MathF.Sin(-longitude * MathF.PI / 180);
            y = y0 + k * p * MathF.Cos(-longitude * MathF.PI / 180);
        }

        return (x, y, p);
    }
}
