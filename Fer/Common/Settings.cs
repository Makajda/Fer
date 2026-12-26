namespace Fer.Common;

public class Settings {
    readonly Storage storage;
    public Settings(Storage storage) {
        this.storage = storage;
        Scale = storage.Get(nameof(Scale), 1);
        Losca = storage.Get(nameof(Losca), 15f);
        Year = storage.Get(nameof(Year), Givend.EraShift);
        Hour = storage.Get(nameof(Hour), 0f);
        Month = storage.Get(nameof(Month), 3f);

    }
    public bool VisibleText { get => field; set => Setp(ref field, value, () => Redraw?.Invoke()); } = true;
    public int Population { get => field; set => Setp(ref field, value, () => Redraw?.Invoke()); } = (int)Givend.MaxPopulation;

    public float Scale { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field; set => Setp(ref field, value, () => { Resize?.Invoke(); SaveAndRedraw(nameof(Losca), value); }); }

    public float Year { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Year), value)); }
    public float Hour { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Hour), value)); }
    public float Month { get => field; set => Setp(ref field, value, () => SaveAndRedraw(nameof(Month), value)); }

    public Action Resize { private get; set; }
    public Action Redraw { private get; set; }

    void SaveAndRedraw(string name, float value) {
        storage.Set(name, value);
        Redraw?.Invoke();
    }

    static bool Setp<T>(ref T field, T value, Action changed = null) {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        changed?.Invoke();
        return true;
    }
}
