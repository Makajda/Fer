namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    readonly float scaleDefault;

    public float Scale { get => field = storage.Get(nameof(Scale), scaleDefault); set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field = storage.Get(nameof(Losca), 0.08f); set => Setp(ref field, value, () => storage.Set(nameof(Losca), value)); }
    public float Dice { get => field = storage.Get(nameof(Dice), 4300); set => Setp(ref field, value, () => storage.Set(nameof(Dice), value)); }
    public bool VisibleText { get => field; set => Setp(ref field, value); } = true;
    public float D00 { get => field = storage.Get(nameof(D00), 10300); set => Setp(ref field, value, () => storage.Set(nameof(D00), value)); }
    public float D90 { get => field = storage.Get(nameof(D90), 20500); set => Setp(ref field, value, () => storage.Set(nameof(D90), value)); }
    public float Mpole { get => field = storage.Get(nameof(Mpole), 0f); set => Setp(ref field, value, () => storage.Set(nameof(Mpole), value)); }
    public float Sunday { get => field = storage.Get(nameof(Sunday), 0f); set => Setp(ref field, value, () => storage.Set(nameof(Sunday), value)); }
    public float Season { get => field = storage.Get(nameof(Season), 0f); set => Setp(ref field, value, () => storage.Set(nameof(Season), value)); }

    public float Radius { get => field; set => Setp(ref field, value); } = 2;
    public float TextIndent { get => field; set => Setp(ref field, value); } = 1;
    public float Thick { get => field; set => Setp(ref field, value); } = 2;
    public float FontSize { get => field; set => Setp(ref field, value); } = 12;


    public Settings(IStorage storage, float scaleDefault) {
        this.storage = storage;
        this.scaleDefault = scaleDefault;
    }
}
