namespace Ferd.Services;
public class MainService(Settings settings) : BindableBase, IDisposable {
    Action redraw = default!;
    public DrawService DrawService { get; private set; } = default!;
    public void Initialize(Mapa mapa, Action invalidateSurface) {
        redraw = invalidateSurface;
        DrawService = new(mapa, settings);
        redraw();
    }
    public void Dispose() {
        GC.SuppressFinalize(this);
        DrawService.Dispose();
    }
}
