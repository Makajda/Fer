using System.Globalization;
using System.IO.Compression;

namespace Fer.Common;

public sealed class Saver {
    public static Mapa Load(Stream stream) {
        using ZipArchive zip = new(stream, ZipArchiveMode.Read);
        var entry = zip.Entries.First();
        using Stream entryStream = entry.Open();
        using StreamReader sr = new(entryStream);
        string json = sr.ReadToEnd();
        return Serializer.Deserialize(json);
    }
    static void Save(string smapa, int id, string path) {
        using FileStream file = new(Path.Combine(path, fileName(id)), FileMode.Create);
        using ZipArchive zip = new(file, ZipArchiveMode.Create);
        var entry = zip.CreateEntry("scheme.json");
        using var entryStream = entry.Open();
        using StreamWriter streamWriter = new(entryStream);
        streamWriter.Write(smapa);
        entryStream.Flush();
    }
    public static void ReloadMapa() {
        Mapa mapa = new();
        mapa.Places.AddSights();
        using StreamReader file = File.OpenText(@"C:\depo\work\Fer\cities15000.txt");
        string line;
        while ((line = file.ReadLine()) != null) {
            string[] parts = line.Split('\t');
            int population = int.Parse(parts[14], CultureInfo.InvariantCulture);
            if (population >= Givend.MinPopulation)
                mapa.Places.Add(new(float.Parse(parts[4], CultureInfo.InvariantCulture), float.Parse(parts[5], CultureInfo.InvariantCulture), parts[1], population));
        }

        string smapa = Serializer.Serialize(mapa);
        Save(smapa, (int)Givend.MinPopulation / 1000, @"C:\depo\source\Fer\Fer\wwwroot");
    }
    static string fileName(int id) => $"m{id}.zip";
}
