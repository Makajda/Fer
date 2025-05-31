namespace Ferd.Services;
public class MainService : BindableBase, IDisposable {
    Action redraw = default!;
    public MainService(Settings settings) {
        Settings = settings;
        Settings.PropertyChanged += DrawPropertyChanged;
    }
    public Settings Settings { get; }
    public DrawService DrawService { get; private set; } = default!;
    public float Pole { get; private set; }
    public void Initialize(Mapa mapa, Action invalidateSurface) {
        redraw = invalidateSurface;
        Poles.Add(mapa.Places);
        DrawService = new(mapa, Settings);
        redraw();
    }
    public void Dispose() {
        GC.SuppressFinalize(this);
        Settings.PropertyChanged -= DrawPropertyChanged;
        DrawService.Dispose();
    }
    void DrawPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => redraw();
}
