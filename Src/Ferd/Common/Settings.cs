namespace Ferd.Common;
public class Settings : BindableBase {
    readonly IStorage storage;
    readonly float scaleDefault;
    public Modit Modit { get => field; set => Setp(ref field, value); }
    public bool Searching { get; set; }

    public float Scale { get => storage.Get(nameof(Scale), scaleDefault); set => storage.Set(nameof(Scale), value); }

    public bool IsLight { get => storage.Get(nameof(IsLight), true); set { storage.Set(nameof(IsLight), value); SetColors(); } }
    public SKColor BackgroundColor { get => field; set => Setp(ref field, value); }
    public SKColor TextColor { get => field; set => Setp(ref field, value); }
    internal SKColor DimedColor { get; set; }

    public float Radius { get => field; set => Setp(ref field, value); } = 14;
    public float Radimi { get => field; set => Setp(ref field, value); } = 5;
    public float TextIndent { get => field; set => Setp(ref field, value); } = 5;
    public float Indent { get => field; set => Setp(ref field, value); } = 8;
    public float Thick { get => field; set => Setp(ref field, value); } = 2;
    public float FontSize { get => field; set => Setp(ref field, value); } = 12;
    public float Magfac { get => field; set => Setp(ref field, value); } = 2.2f;


    public Settings(IStorage storage, float scaleDefault) {
        this.storage = storage;
        this.scaleDefault = scaleDefault;
        SetColors();
    }
    void SetColors() {
        if (IsLight) {
            BackgroundColor = SKColors.White;
            DimedColor = SKColors.LightGray;
            TextColor = SKColors.Black;
        }
        else {
            BackgroundColor = SKColors.Black;
            DimedColor = new(63, 63, 63);
            TextColor = SKColors.White;
        }
    }
}
