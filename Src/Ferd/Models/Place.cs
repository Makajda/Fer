namespace Ferd.Models;
public class Place(float latitude = 0, float longitude = 0, string name = "") {
    public Place(int t, int tm, int g, int gm, string name) : this(t + tm / 60, g + gm / 60, name) { }
    public Place(int t, int tm, int ts, int g, int gm, int gs, string name) : this(t + tm / 60 + ts / 3600, g + gm / 60 + gs / 3600, name) { }
    public string Name { get; set; } = name;
    public float Latitude { get; set; } = latitude;
    public float Longitude { get; set; } = longitude;
    public int Population { get; set; }
}
