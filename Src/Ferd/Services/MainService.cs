namespace Ferd.Services;
public class MainService : BindableBase, IDisposable {
    readonly Settings settings;
    Action redraw = default!;
    public MainService(Settings settings) {
        this.settings = settings;
        DrawService = new(settings);
    }
    public DrawService DrawService { get; set; }
    public void Initialize(Action invalidateSurface) {
        redraw = invalidateSurface;
    }
    public void Dispose() {
        GC.SuppressFinalize(this);
        DrawService.Dispose();
    }
}
