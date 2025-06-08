
namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    Action? redraw;
    Action? resize;
    public Settings(IStorage storage, float scaleDefault) {
        this.storage = storage;
        Scale = storage.Get(nameof(Scale), scaleDefault);
        Losca = storage.Get(nameof(Losca), 0.04f);
        Mpole = storage.Get(nameof(Mpole), Givend.EraShift);
        Hour = storage.Get(nameof(Hour), 0f);
        Month = storage.Get(nameof(Month), 3f);

    }
    public bool VisibleText { get => field; set => Setp(ref field, value, () => redraw?.Invoke()); } = true;
    public int Population { get => field; set => Setp(ref field, value, () => redraw?.Invoke()); } = (int)Givend.MaxPopulation;

    public float Scale { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field; set => Setp(ref field, value, () => { resize?.Invoke(); SaveAndRedraw(nameof(Losca), value); }); }

    public float Mpole { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Mpole), value)); }
    public float Hour { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Hour), value)); }
    public float Month { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Month), value)); }

    public void Initialize(Action redraw, Action resize) { this.redraw = redraw; this.resize = resize; }
    void SaveAndRedraw(string name, float value) {
        storage.Set(name, value);
        redraw?.Invoke();
    }
}
