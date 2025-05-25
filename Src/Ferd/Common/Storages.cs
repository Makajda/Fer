using System.IO.Compression;
using System.Text.Json;

namespace Ferd.Common;
//IStorage
public interface IStorage {
    public bool Get(string key, bool defaultValue);
    public void Set(string key, bool value);
    public int Get(string key, int defaultValue);
    public void Set(string key, int value);
    public float Get(string key, float defaultValue);
    public void Set(string key, float value);
    public string Get(string key, string defaultValue);
    public void Set(string key, string value);
}
//Saver
public static class Saver {
    public static string Serialize(Mapa mapa) {
        return JsonSerializer.Serialize(mapa, Givend.SerializerOptions);
    }
    public static Mapa Deserialize(string json) {
        Mapa mapa = JsonSerializer.Deserialize<Mapa>(json, Givend.SerializerOptions) ?? new();
        return mapa;
    }
    public static string FileName(int id) => $"m{id}.zip";
    public static Mapa Open(Stream stream) {
        using ZipArchive zip = new(stream, ZipArchiveMode.Read);
        var entry = zip.Entries.First();
        using Stream entryStream = entry.Open();
        using StreamReader sr = new(entryStream);
        string json = sr.ReadToEnd();
        return Deserialize(json);
    }
    public static async Task Save(Mapa mapa, int id) {
        string smapa = Serialize(mapa);
        await Save(smapa, id, @"C:\depo\source\Fer\Src\Ferp\Resources\Raw");
        await Save(smapa, id, string.Empty);
    }
    static async Task Save(string smapa, int id, string path) {
        using FileStream file = new(Path.Combine(path, FileName(id)), FileMode.Create);
        using ZipArchive zip = new(file, ZipArchiveMode.Create);
        var entry = zip.CreateEntry("scheme.json");
        using var entryStream = entry.Open();
        using StreamWriter streamWriter = new(entryStream);
        await streamWriter.WriteAsync(smapa);
        entryStream.Flush();
    }
}
