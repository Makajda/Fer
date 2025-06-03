namespace Ferd.Models;
public class Place(float latitude, float longitude, string name = "") {
    public Place(int t, int tm, int g, int gm, string name) : this(t + tm / 60f, g + gm / 60f, name) { }
    public Place(int t, int tm, int ts, int g, int gm, int gs, string name) : this(t + tm / 60f + ts / 3600f, g + gm / 60f + gs / 3600f, name) { }
    public string Name { get; set; } = name;
    public float Latitude { get; set; } = latitude;
    public float Longitude { get; set; } = longitude;
    public int Population { get; set; }
}
