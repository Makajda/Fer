namespace Ferp.Views;
public partial class MainPage : ContentPage, IDisposable {
    readonly MainService mainService;
    public MainPage() {
        InitializeComponent();

        Givend.SetDeviceDensity(DeviceDisplay.MainDisplayInfo.Density);
        DeviceDisplay.MainDisplayInfoChanged += (_, e) => Givend.SetDeviceDensity(DeviceDisplay.MainDisplayInfo.Density);

        BindingContext = mainService = new(new Storage(), 1f);
        //Saver.ReloadMapa();
    }
    public void Dispose() { GC.SuppressFinalize(this); mainService.Dispose(); }
    void ContentPage_Loaded(object _, EventArgs __) => mainService.Settings.Initialize(canvasView.InvalidateSurface, mainService.DrawService.SetMapaSize);
    void CanvasView_SizeChanged(object _, EventArgs __) => mainService.DrawService.SetDevice(Givend.Density(canvasView.Width), Givend.Density(canvasView.Height));
    void CanvasView_PaintSurface(object _, SKPaintSurfaceEventArgs e) => mainService.DrawService.Draw(e.Surface.Canvas);
    void CanvasView_PanUpdated(object _, PanUpdatedEventArgs e) {
        if (e.StatusType == GestureStatus.Started)
            mainService.DrawService.PanUpdatedStarted();
        else if (e.StatusType == GestureStatus.Running && mainService.DrawService.PanUpdatedRunning(Givend.Density(e.TotalX), Givend.Density(e.TotalY)))
            canvasView.InvalidateSurface();
    }
    void CanvasView_PinchUpdated(object _, PinchGestureUpdatedEventArgs e) {
        if (e.Status == GestureStatus.Started)
            mainService.DrawService.PinchUpdatedStarted();
        else if (e.Status == GestureStatus.Running && mainService.DrawService.PinchUpdatedRunning(Givend.Density(e.Scale - 1)))
            canvasView.InvalidateSurface();
    }

    void Button_Clicked(object sender, EventArgs e) => App.Current?.Quit();

    void DecreaseYear_Clicked(object _, EventArgs __) => mainService.Settings.Mpole -= 25;
    void DecreaseYear1_Clicked(object _, EventArgs __) => mainService.Settings.Mpole -= 1;
    void IncreaseYear1_Clicked(object _, EventArgs __) => mainService.Settings.Mpole += 1;
    void IncreaseYear_Clicked(object _, EventArgs __) => mainService.Settings.Mpole += 25;

#if WINDOWS
    protected override void OnHandlerChanged() {
        base.OnHandlerChanged();
        if (canvasView.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.Canvas canvasWin) {
            canvasWin.PointerWheelChanged += (s, e) => {
                float delta = e.GetCurrentPoint(canvasWin).Properties.MouseWheelDelta / 4;
                if (e.KeyModifiers == Windows.System.VirtualKeyModifiers.Control) mainService.DrawService.PointerScale(delta);
                else if (e.KeyModifiers == Windows.System.VirtualKeyModifiers.Shift) mainService.DrawService.PointerPanHorizontal(delta);
                else mainService.DrawService.PointerPanVertical(delta);
                e.Handled = true;
                canvasView.InvalidateSurface();
            };
        }
    }
#endif
}
