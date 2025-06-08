namespace Ferd.Services;
public partial class DrawService {
    SKRect pan = new();
    float pinch;

    public void PanUpdatedStarted() => pan = clip;
    public bool PanUpdatedRunning(float totalX, float totalY) {
        float x = totalX / settings.Scale;
        float y = totalY / settings.Scale;
        bool h = PanHorizontal(x > 0, pan.Left - x, pan.Right - x);
        bool v = PanVertical(y > 0, pan.Top - y, pan.Bottom - y);
        return v || h;
    }
    public void PinchUpdatedStarted() => pinch = settings.Scale;
    public bool PinchUpdatedRunning(float eScale) => SetScale(settings.Scale + eScale * pinch / 1.5f);
    public bool SetScale(float scale) {
        if (scale < 0.3f) return false;//<-------------------return false;
        float k = (1 / scale - 1 / settings.Scale) / 2;
        settings.Scale = scale;
        SetClip(false, k);
        return true;
    }
    bool PanHorizontal(bool direct, float left, float right) {
        if (direct && 250 - clip.Left * settings.Scale < device.Width - world.Left || !direct && 250 + clip.Right * settings.Scale < device.Width + world.Right) {
            clip.Left = left;
            clip.Right = right;
            return true;
        }

        return false;
    }
    bool PanVertical(bool direct, float top, float bottom) {
        if (direct && 250 - clip.Top * settings.Scale < device.Height - world.Top || !direct && 250 + clip.Bottom * settings.Scale < device.Height + world.Bottom) {
            clip.Top = top;
            clip.Bottom = bottom;
            return true;
        }

        return false;
    }

    public bool PointerScale(float delta) => SetScale(settings.Scale + delta / 200);
    public bool PointerPanHorizontal(float delta) => PanHorizontal(delta > 0, clip.Left - delta, clip.Right - delta);
    public bool PointerPanVertical(float delta) => PanVertical(delta > 0, clip.Top - delta, clip.Bottom - delta);
}
