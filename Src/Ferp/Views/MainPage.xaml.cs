using SkiaSharp.Views.Maui;

namespace Ferp.Views;
public partial class MainPage : ContentPage {
    public MainPage() {
        InitializeComponent();
    }
    async void ContentPage_Loaded(object _, EventArgs e) => await Task.CompletedTask;
    void CanvasView_SizeChanged(object _, EventArgs e) { }
    void CanvasView_PaintSurface(object _, SKPaintSurfaceEventArgs e) { }
    async void CanvasView_Tapped(object _, TappedEventArgs e) => await Task.CompletedTask;
    void CanvasView_PanUpdated(object _, PanUpdatedEventArgs e) { }
    void CanvasView_PinchUpdated(object _, PinchGestureUpdatedEventArgs e) { }
}
