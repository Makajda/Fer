using System.Resources;

namespace Ferd.Common;
static class Resourcer {
    internal static SKBitmap GetBitmap(string name) => SKBitmap.Decode(GetBytes(name));
    internal static Mapa GetMapa() {
        using MemoryStream stream = new(GetBytes("m500"));
        return Saver.Load(stream);
    }
    static byte[] GetBytes(string name) {
        ResourceManager rm = new("Ferd.Common.Resources.Data", typeof(Resourcer).Assembly);
        object? res = rm.GetObject(name);
        if (res is null) throw new FileNotFoundException($"Resource '{name}' not found in the assembly Ferd.Common.Resources.Data.");
        return (byte[])res;
    }
}
