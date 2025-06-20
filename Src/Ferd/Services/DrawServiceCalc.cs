namespace Ferd.Services;
public partial class DrawService {
    SKRect clip = new();
    SKRect world = new();
    SKSize device = new();

    public void SetDevice(float width, float height) {
        device.Width = width; device.Height = height; SetClip();
    }
    public void SetMapaSize() {
        paint.Style = SKPaintStyle.Fill;
        float left = float.MaxValue, top = float.MaxValue, right = 0, bottom = 0;
        foreach (var item in mapa.Places) {
            (SKRect rect, _) = Measures(item);
            left = MathF.Min(left, rect.Left);
            top = MathF.Min(top, rect.Top);
            right = MathF.Max(right, rect.Right);
            bottom = MathF.Max(bottom, rect.Bottom);
        }

        world.Left = left; world.Top = top; world.Right = right; world.Bottom = bottom;
        SetClip();
    }

    (SKRect, SKPoint) Measures(Place item) {
        SKPoint point = Coord(item);
        font.MeasureText(item.Name, out SKRect fontBounds, paint);
        return (new SKRect(point.X - radius, point.Y + fontBounds.Top, point.X + radius + fontBounds.Width, point.Y + radius), point);
    }

    SKPoint Coord(Place item) {
        float dist = Dila(item.Latitude);
        float ron = item.Longitude * MathF.PI / 180;
        return new(dist * MathF.Sin(ron), dist * MathF.Cos(ron));
    }
    float Dila(float latitude) {
        const float lon = 40008.55f / 360;//1 degree meridian, const float lat = 40075.696f / 360;//1 degree equator
        return (90 - latitude) * lon * settings.Losca / Givend.ScaleLosca;
    }
    void SetClip(bool center = true, float k = 0) {
        float w = device.Width / settings.Scale;
        float h = device.Height / settings.Scale;
        if (center) {
            clip.Left = world.Left + (world.Width - w) / 2;
            clip.Top = world.Top + (world.Height - h) / 2;
        }
        else {
            clip.Left -= device.Width * k;
            clip.Top -= device.Height * k;
        }

        clip.Right = clip.Left + w;
        clip.Bottom = clip.Top + h;
    }
}
