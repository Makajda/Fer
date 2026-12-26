using System.Globalization;

namespace Fer.Common;

public class Givend {
    //double for slider maui
    public const double MinPopulation = 500_000;
    public const double MaxPopulation = 5_000_000;

    public const double MinLosca = 5;
    public const double MaxLosca = 50;
    public const float CoLosca = 500f;

    //public const double Era = 12_000;
    public const double Era = 9_000;
    //public const double Era = 7_200;
    //public const double Era = 3_600;
    public const float EraShift = (float)Era * 3f / 4f;
    public const float Era180 = (float)Era / 2f;

    public static string GetMonthName(float month) => CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month < 1 ? 12 : (int)MathF.Round(month, 0));
    public static float GetYear(float year) => year + 2012 - EraShift;
    internal static float Dist(SKPoint p1, SKPoint p2) => MathF.Sqrt(MathF.Pow(p1.X - p2.X, 2) + MathF.Pow(p1.Y - p2.Y, 2));

    // Device density
    static float deviceDensity = 1f;
    public static void SetDeviceDensity(double density) => deviceDensity = (float)density;
    public static float Density(double value) => (float)value * deviceDensity;
}

