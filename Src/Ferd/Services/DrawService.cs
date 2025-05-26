namespace Ferd.Services;
public partial class DrawService(Mapa mapa, Settings settings) : IDisposable {
    readonly SKFont font = new();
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
        //PlaceShape(new() { Name = "SPol", Latitude = -90, Longitude = 0 });
        //foreach (var item in mapa.Places.Where(n => n.Name.Contains("Pau") || n.Name.Contains("Mex")))
        foreach (var item in mapa.Places.Where(n => n.Latitude >= 0))
            PlaceShape(item);
    }

    void PlaceShape(Place item) {
        float x = Tlon(item.Longitude);
        float y = Tlat(item.Latitude);
        canvas.DrawCircle(x, y, settings.Radius, paintLine);
        //canvas.DrawText($"{item.Name} {item.Latitude} {item.Longitude} {x - x0:N0} {y - y0:N0}", x + settings.Radius + settings.TextIndent, y + settings.Radius / 2, font, paintName);
        canvas.DrawText($"{item.Name} {item.Latitude:N0} {item.Longitude:N0}", x + settings.Radius + settings.TextIndent, y + settings.Radius / 2, font, paintName);
    }

    const float k = 5f;
    const float x0 = 500;
    const float y0 = 100;
    float Tlon(double longitude) => x0 + (float)(k * longitude * Math.PI / 180 * 40008.55 / 360);//40008.55 меридиан
    float Tlat(double latitude) => y0 + (float)(k * Math.Cos(latitude * Math.PI / 180) * 40075.696 / 360);//40075.696 экватор
}
