using System.Globalization;

namespace Ferp.Views;
public partial class MainPage : ContentPage {
    readonly MainService mainService;
    public MainPage() {
        InitializeComponent();
        BindingContext = mainService = new(new Storage(), 1.5f);
    }
    async void ContentPage_Loaded(object _, EventArgs __) => await mainService.Initialize(canvasView.InvalidateSurface, LoadCities, LoadBitmaps);
    void CanvasView_SizeChanged(object _, EventArgs e) { }//todo:size changed
    void CanvasView_PaintSurface(object _, SKPaintSurfaceEventArgs e) => mainService.DrawService?.Draw(e.Surface.Canvas);
    async void CanvasView_Tapped(object _, TappedEventArgs e) => await Task.CompletedTask;//todo:tapped
    void CanvasView_PanUpdated(object _, PanUpdatedEventArgs e) { }
    void CanvasView_PinchUpdated(object _, PinchGestureUpdatedEventArgs e) { }

    void Button_Clicked(object sender, EventArgs e) => App.Current?.Quit();

    static async Task LoadCities(Mapa mapa) {
        //TODO: save to file mapa
        using StreamReader file = File.OpenText(@"C:\depo\work\Fer\cities15000.txt");
        string? line, s = null;
        int count = 1000000000;
        while ((line = await file.ReadLineAsync()) != null && --count > 0) {
            string[] parts = line.Split('\t');
            int population = int.Parse(parts[14]);
            if (population < 4_000_000) continue;
            Place place = new(float.Parse(parts[4], CultureInfo.InvariantCulture), float.Parse(parts[5], CultureInfo.InvariantCulture), parts[1]) { Population = population };
            s += $"City: {place.Name}, population={place.Population:N0} Latitude: {place.Latitude}, Longitude: {place.Longitude}{Environment.NewLine}";
            mapa.Places.Add(place);
        }
    }

    static async Task<(SKBitmap, SKBitmap)> LoadBitmaps() {
        using var streamSun = await FileSystem.OpenAppPackageFileAsync("sun.png");
        SKBitmap sun = SKBitmap.Decode(streamSun);
        using var streamVortex = await FileSystem.OpenAppPackageFileAsync("vortex.png");
        SKBitmap vortex = SKBitmap.Decode(streamVortex);
        return (sun, vortex);
    }
}
