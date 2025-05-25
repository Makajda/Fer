namespace Ferd.Services;
public partial class DrawService(Settings settings) : IDisposable {
    readonly SKFont font = new();
    readonly SKPaint paintLine = new() { IsAntialias = true, StrokeCap = SKStrokeCap.Round, StrokeWidth = 1 };
    readonly SKPaint paintName = new() { IsAntialias = true, Style = SKPaintStyle.Fill, StrokeWidth = 1 };
    readonly SKPath path = new();

    SKCanvas canvas = default!;
    Mapa mapa = default!;

    public void Dispose() {
        GC.SuppressFinalize(this);
        font.Dispose();
        paintLine.Dispose();
        paintName.Dispose();
        path.Dispose();
    }

    public void SetMapa(Mapa mapa) { this.mapa = mapa; SetClip(); }

    void SetClip() {
    }

    public void Draw(SKCanvas canvas) {
        if (mapa is null) return;//<---------------------------return if long opening
        this.canvas = canvas;
        canvas.Clear(SKColors.White);
        canvas.Scale(settings.Scale);

        paintLine.StrokeWidth = 3;
        foreach (var item in mapa.Places)
            PlaceShape(item);
    }

    void PlaceShape(Place item) {
    }
}
