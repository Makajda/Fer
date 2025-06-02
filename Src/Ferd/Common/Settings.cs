namespace Ferd.Common;
public class Settings(IStorage storage, float scaleDefault) : BindableBase {
    public float Scale { get => field = storage.Get(nameof(Scale), scaleDefault); set => Setp(ref field, value, () => storage.Set(nameof(Scale), value)); }
    public float Losca { get => field = storage.Get(nameof(Losca), 0.08f); set => Setp(ref field, value, () => storage.Set(nameof(Losca), value)); }
    public bool VisibleText { get => field; set => Setp(ref field, value); } = true;
    public float Mpole { get => field = storage.Get(nameof(Mpole), 0f); set => Setp(ref field, value, () => storage.Set(nameof(Mpole), value)); }
    public float Hour { get => field = storage.Get(nameof(Hour), 0f); set => Setp(ref field, value, () => storage.Set(nameof(Hour), value)); }
    public float Month { get => field = storage.Get(nameof(Month), 1f); set => Setp(ref field, value, () => storage.Set(nameof(Month), value)); }
}
