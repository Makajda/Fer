namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    public Settings(IStorage storage) {
        this.storage = storage;
        Scale = storage.Get(nameof(Scale), 1);
        Losca = storage.Get(nameof(Losca), 0.04f);
        Mpole = storage.Get(nameof(Mpole), Givend.EraShift);
        Hour = storage.Get(nameof(Hour), 0f);
        Month = storage.Get(nameof(Month), 3f);

    }
    public bool VisibleText { get => field; set => Setp(ref field, value, () => Redraw?.Invoke()); } = true;
    public int Population { get => field; set => Setp(ref field, value, () => Redraw?.Invoke()); } = (int)Givend.MaxPopulation;

    public float Scale { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field; set => Setp(ref field, value, () => { Resize?.Invoke(); SaveAndRedraw(nameof(Losca), value); }); }

    public float Mpole { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Mpole), value)); }
    public float Hour { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Hour), value)); }
    public float Month { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Month), value)); }

    public Action? Resize { private get; set; }
    public Action? Redraw { private get; set; }

    void SaveAndRedraw(string name, float value) {
        storage.Set(name, value);
        Redraw?.Invoke();
    }
}
