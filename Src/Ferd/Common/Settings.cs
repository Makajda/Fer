namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    public Settings(IStorage storage, float scaleDefault) {
        this.storage = storage;
        Scale = storage.Get(nameof(Scale), scaleDefault);
        Losca = storage.Get(nameof(Losca), 0.08f);
        Mpole = storage.Get(nameof(Mpole), Givend.EraShift);
        Hour = storage.Get(nameof(Hour), 0f);
        Month = storage.Get(nameof(Month), 1f);

    }
    public float Scale { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Losca), value)); }
    public bool VisibleText { get => field; set => Setp(ref field, value); } = true;
    public int Population { get => field; set => Setp(ref field, value); } = (int)Givend.MaxPopulation;
    public float Mpole { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Mpole), value)); }
    public float Hour { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Hour), value)); }
    public float Month { get => field; set => Setp(ref field, value, () => storage.Set(nameof(Month), value)); }
}
