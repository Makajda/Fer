namespace Ferp.Views;
public partial class MainPage : ContentPage {
    readonly MainService mainService;
    public MainPage() {
        InitializeComponent();
        BindingContext = mainService = new(new Storage(), 1.5f);
        //Saver.ReloadMapa();
    }
    void ContentPage_Loaded(object _, EventArgs __) => mainService.Initialize(canvasView.InvalidateSurface);
    void CanvasView_SizeChanged(object _, EventArgs e) { }//todo:size changed
    void CanvasView_PaintSurface(object _, SKPaintSurfaceEventArgs e) => mainService.DrawService?.Draw(e.Surface.Canvas);
    async void CanvasView_Tapped(object _, TappedEventArgs e) => await Task.CompletedTask;//todo:tapped
    void CanvasView_PanUpdated(object _, PanUpdatedEventArgs e) { }
    void CanvasView_PinchUpdated(object _, PinchGestureUpdatedEventArgs e) { }

    void Button_Clicked(object sender, EventArgs e) => App.Current?.Quit();

    void DecreaseYear_Clicked(object _, EventArgs __) => mainService.Settings.Mpole -= 50;
    void DecreaseYear1_Clicked(object _, EventArgs __) => mainService.Settings.Mpole -= 1;
    void IncreaseYear1_Clicked(object _, EventArgs __) => mainService.Settings.Mpole += 1;
    void IncreaseYear_Clicked(object _, EventArgs __) => mainService.Settings.Mpole += 50;
}
