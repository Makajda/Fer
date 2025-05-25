using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Ferd.Common;
public enum Modit { Norm, Drag, Align }
public enum Segex { None, Left, Right }
public record Filid(int Id, string Name, string Country);
public enum RouteVariants { Optimal, Line, Happy }
public struct Point(double x, double y) {
    public float X { get; set; } = (float)x;
    public float Y { get; set; } = (float)y;
}
public record RouteTotal(List<int> Segments, float Weight, List<RouteHop> Route);
public class RouteHop(float weight, SKColor color, string name1, string name2) {
    public float Weight { get; set; } = weight;
    public SKColor Color { get; set; } = color;
    public string Name1 { get; set; } = name1;
    public string Name2 { get; set; } = name2;
}
public static class Givend {
    static float deviceDensity = 1f;
    public static void SetDeviceDensity(double density) => deviceDensity = (float)density;
    public static float Density(double value) => (float)value * deviceDensity;
    public static string GetMinsec(float total) => MathF.Abs(total - 1) > float.Epsilon ? $"{MathF.Truncate(total / 60)}:{total % 60:00}" : string.Empty;
    public static string NameLine(string name, bool? on = false) => on.HasValue ? (on.Value ? name.Replace(' ', '#') : name.Replace('#', ' ')) : name.Contains('#') ? name.Replace('#', ' ') : name.Replace(' ', '#');
    public static float Dist(SKPoint p1, SKPoint p2) => MathF.Sqrt(MathF.Pow(p1.X - p2.X, 2) + MathF.Pow(p1.Y - p2.Y, 2));
    public static float Dist(float x1, float y1, float x2, float y2) => MathF.Sqrt(MathF.Pow(x1 - x2, 2) + MathF.Pow(y1 - y2, 2));
    public static bool GetPosition(Point? p, float scale, out float x, out float y) {
        if (p.HasValue) {
            x = Density(p.Value.X) / scale;
            y = Density(p.Value.Y) / scale;
            return true;
        }

        x = y = 0;
        return false;
    }

    public static JsonSerializerOptions SerializerOptions { get; } = new() {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };
    static Givend() {
        SerializerOptions.Converters.Add(new SKColorJsonConverter());
    }
}
