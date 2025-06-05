namespace Ferd.Models;
public record Place(float Latitude, float Longitude, string Name = "", int Population = 0, bool IsAdop = false) {
    public Place() : this(0f, 0f) { }
    public Place(int t, int tm, int g, int gm, string name = "", int population = 0, bool isAdop = false) : this(t + tm / 60f, g + gm / 60f, name, population, isAdop) { }
    public Place(int t, int tm, int ts, int g, int gm, int gs, string name = "", int population = 0, bool isAdop = false) : this(t + tm / 60f + ts / 3600f, g + gm / 60f + gs / 3600f, name, population, isAdop) { }
}
