using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ferd.Common;
public class SKColorJsonConverter : JsonConverter<SKColor> {
    public override SKColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => HexStringToColor(reader.GetString());
    public override void Write(Utf8JsonWriter writer, SKColor value, JsonSerializerOptions options) {
        writer.WriteStringValue(ColorToHexString(value));
    }
    public static string ColorToHexString(SKColor color) =>
        "#" + color.Alpha.ToString("X2") + color.Red.ToString("X2") + color.Green.ToString("X2") + color.Blue.ToString("X2");
    static SKColor HexStringToColor(string? hexstring) {
        if (hexstring is not null && hexstring.Length > 8) {
            var a = GetByteColor(hexstring.Substring(1, 2));
            var r = GetByteColor(hexstring.Substring(3, 2));
            var g = GetByteColor(hexstring.Substring(5, 2));
            var b = GetByteColor(hexstring.Substring(7, 2));
            return new(r, g, b, a);
        }

        return default;

        static byte GetByteColor(string s) {
            byte.TryParse(s, System.Globalization.NumberStyles.HexNumber, null, out byte b);
            return b;
        }
    }
}
