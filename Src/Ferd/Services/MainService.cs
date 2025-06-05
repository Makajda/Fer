namespace Ferd.Services;
public class MainService : BindableBase, IDisposable {
    Mapa mapa = default!;
    Action redraw = default!;
    public MainService(IStorage storage, float scaleDefault) {
        Settings = new(storage, scaleDefault);
    }
    public Settings Settings { get; }
    public DrawService DrawService { get; private set; } = default!;
    public void Initialize(Action invalidateSurface) {
        redraw = invalidateSurface;
        mapa = Resourcer.GetMapa();
        DrawService = new(mapa, Resourcer.GetBitmap("sun"), Resourcer.GetBitmap("vortex"), Settings);
        Settings.PropertyChanged += DrawPropertyChanged;
        redraw();
    }
    public void Dispose() {
        GC.SuppressFinalize(this);
        Settings.PropertyChanged -= DrawPropertyChanged;
        DrawService.Dispose();
    }
    void DrawPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => redraw();
}
