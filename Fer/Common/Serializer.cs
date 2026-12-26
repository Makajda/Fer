using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Fer.Common;

static class Serializer {
    public static JsonSerializerOptions SerializerOptions { get; } = new() {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };
    public static string Serialize(Mapa mapa) => JsonSerializer.Serialize(mapa, SerializerOptions);
    public static Mapa Deserialize(string json) => JsonSerializer.Deserialize<Mapa>(json, SerializerOptions) ?? new();
}
