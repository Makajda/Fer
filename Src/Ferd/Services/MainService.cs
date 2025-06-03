namespace Ferd.Services;
public class MainService : BindableBase, IDisposable {
    readonly Mapa mapa = new();
    Action redraw = default!;
    public MainService(IStorage storage, float scaleDefault) {
        Settings = new(storage, scaleDefault);
    }
    public Settings Settings { get; }
    public DrawService DrawService { get; private set; } = default!;
    public async Task Initialize(Action invalidateSurface, Func<Mapa, Task> loadCities, Func<Task<(SKBitmap, SKBitmap)>> loadBitmaps) {
        redraw = invalidateSurface;
        mapa.Places.AddSights();
        await loadCities(mapa);
        var (sun, vortex) = await loadBitmaps();
        DrawService = new(mapa, sun, vortex, Settings);
        redraw();
        Settings.PropertyChanged += DrawPropertyChanged;
    }
    public void Dispose() {
        GC.SuppressFinalize(this);
        Settings.PropertyChanged -= DrawPropertyChanged;
        DrawService.Dispose();
    }
    void DrawPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => redraw();
}
