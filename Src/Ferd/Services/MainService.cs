namespace Ferd.Services;
public class MainService : BindableBase, IDisposable {
    readonly Mapa mapa;
    public MainService(IStorage storage) {
        Settings = new(storage);
        mapa = Resourcer.GetMapa();
        DrawService = new(mapa, Settings, Resourcer.GetBitmap("sun"), Resourcer.GetBitmap("vortex"));
        Settings.Resize = DrawService.SetMapaSize;
        DrawService.SetMapaSize();
    }
    public Settings Settings { get; }
    public DrawService DrawService { get; private set; } = default!;
    public void Dispose() {
        GC.SuppressFinalize(this);
        DrawService.Dispose();
    }
}
