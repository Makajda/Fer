using System.Globalization;

namespace Ferp.Views;
public partial class MainPage : ContentPage {
    readonly Settings settings;
    readonly MainService mainService;
    public MainPage() {
        InitializeComponent();

        settings = new(new Storage(), 1.5f);
        mainService = new(settings);
        BindingContext = mainService;
        SetBinding(BackgroundColorProperty, Binding.Create<Settings, SKColor>(static n => n.BackgroundColor, BindingMode.Default, new SKColorToColorConverter(), null, null, settings));
    }
    async void ContentPage_Loaded(object _, EventArgs e) {
        using StreamReader file = File.OpenText(@"C:\depo\work\Fer\cities15000.txt");
        Mapa mapa = new();
        string? line, s = null;
        int count = 1000000000;
        while ((line = await file.ReadLineAsync()) != null && --count > 0) {
            string[] parts = line.Split('\t');
            int population = int.Parse(parts[14]);
            if (population < 3_000_000) continue;
            Place place = new() { Name = parts[1], Latitude = float.Parse(parts[4], CultureInfo.InvariantCulture), Longitude = float.Parse(parts[5], CultureInfo.InvariantCulture), Population = population };
            s += $"City: {place.Name}, population={place.Population:N0} Latitude: {place.Latitude}, Longitude: {place.Longitude}{Environment.NewLine}";
            mapa.Places.Add(place);
        }

        Poluses.Adop(mapa.Places);
        Poluses.NOAA(mapa.Places);
        //Poluses.Wiki(mapa.Places);
        //Poluses.ChatGpt(mapa.Places, "c");
        //Poluses.IGRF_VMM(mapa.Places, "i");

        //TODO: save to file mapa
        mainService.Initialize(mapa, canvasView.InvalidateSurface);
    }
    void CanvasView_SizeChanged(object _, EventArgs e) { }
    void CanvasView_PaintSurface(object _, SKPaintSurfaceEventArgs e) => mainService.DrawService?.Draw(e.Surface.Canvas);
    async void CanvasView_Tapped(object _, TappedEventArgs e) => await Task.CompletedTask;
    void CanvasView_PanUpdated(object _, PanUpdatedEventArgs e) { }
    void CanvasView_PinchUpdated(object _, PinchGestureUpdatedEventArgs e) { }

    void Button_Clicked(object sender, EventArgs e) => App.Current?.Quit();
}
