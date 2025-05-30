namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    readonly float scaleDefault;

    public float Scale { get => field = storage.Get(nameof(Scale), scaleDefault); set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field = storage.Get(nameof(Losca), 0.08f); set => Setp(ref field, value, () => storage.Set(nameof(Losca), value)); }
    public float Dice { get => field = storage.Get(nameof(Dice), 4300); set => Setp(ref field, value, () => storage.Set(nameof(Dice), value)); }

    public float Radius { get => field; set => Setp(ref field, value); } = 3;
    public float TextIndent { get => field; set => Setp(ref field, value); } = 1;
    public float Thick { get => field; set => Setp(ref field, value); } = 2;
    public float FontSize { get => field; set => Setp(ref field, value); } = 12;


    public Settings(IStorage storage, float scaleDefault) {
        this.storage = storage;
        this.scaleDefault = scaleDefault;
    }
}
