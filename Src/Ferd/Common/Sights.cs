namespace Ferd.Common;
public static class Sights {
    public const float Tn = 23.4377766f;
    public const float Ts = -23.4377766f;
    public static readonly Place A = new(81.3f, -110.8f);//x2001
    public static readonly Place C = new(-90, 0);
    public static void AddSights(this List<Place> items) {
        Adop(items);

        //Wiki(items, "w");
        //ChatGpt(items, "c");
        //IGRF_VMM(items, "f");
        //NOAA(items, "a");
        //Expeditions(items, "x");
        //Ices(items, "ice");
    }
    static void Adop(List<Place> items, string prefix = "") {
        items.Add(new(90, 0, "90,0", 0, true));
        items.Add(new(0, 0, "0,0", 0, true));
        items.Add(new(-90, 0, "-90,0", 0, true));
        items.Add(new(72f, -40f, "Greenland", 0, true));
        items.Add(new(21.5f, -158f, "Hawaii", 0, true));
        items.Add(new(61, 13, 0, -149, -53, -37, "Anchorage", 0, true));
        items.Add(new(65, 47, 169, 1, "Diomede", 0, true));
        items.Add(new(-36.848530f, 174.763490f, "Auckland", 0, true));
        items.Add(new(-7, -18, -48, 72, 24, 40, "Diego Garcia", 0, true));
        items.Add(new(-54, -15, -36, 45, "South Georgia", 0, true));
        items.Add(new(-49, -21, 70, 13, "Port-aux-Français", 0, true));
    }
    static void Wiki(List<Place> items, string prefix = "") {
        items.Add(new(70.5f, -96.2f, $"{prefix}1900"));
        items.Add(new(71.8f, -98, $"{prefix}1925"));
        items.Add(new(74.6f, -100.8f, $"{prefix}1950"));
        items.Add(new(74, 42, -94, -54, $"{prefix}1962"));
        items.Add(new(76.2f, -100.7f, $"{prefix}1975"));
        items.Add(new(78, 18, -104, 0, $"{prefix}1994"));
        items.Add(new(81, -109.7f, $"{prefix}1900"));
        items.Add(new(81, 18, -110, -48, $"{prefix}2001"));
        items.Add(new(82, 42, -114, -24, $"{prefix}2005"));
        items.Add(new(85, -132.6f, $"{prefix}2010"));
        items.Add(new(85.9f, -147, $"{prefix}2012"));
        items.Add(new(85.9f, -148, $"{prefix}2013"));
        items.Add(new(86.494f, -162.867f, $"{prefix}2020"));
        items.Add(new(86.4f, 156.786f, $"{prefix}2021"));
        items.Add(new(85.6f, 139.27f, $"{prefix}2025"));
        items.Add(new(84.72f, 126.07f, $"{prefix}2030"));
    }
    static void ChatGpt(List<Place> items, string prefix = "") {
        items.Add(new(70.0f, -96f, $"{prefix}1900"));
        items.Add(new(70.1f, -99.1f, $"{prefix}1920"));
        items.Add(new(71.3f, -100f, $"{prefix}1940"));
        items.Add(new(72.6f, -101.4f, $"{prefix}1960"));
        items.Add(new(76.5f, -100f, $"{prefix}1980"));
        items.Add(new(80.7f, -109.7f, $"{prefix}2000"));
        items.Add(new(82.7f, -114.4f, $"{prefix}2005"));
        items.Add(new(84.9f, -131f, $"{prefix}2010"));
        items.Add(new(86.4f, -160f, $"{prefix}2015"));
        items.Add(new(86.5f, 164f, $"{prefix}2020"));
        items.Add(new(86.9f, 191.4f, $"{prefix}2025"));
    }
    static void IGRF_VMM(List<Place> items, string prefix = "") {
        items.Add(new(76.15f, -100.64f, $"{prefix}1975"));
        items.Add(new(76.91f, -101.68f, $"{prefix}1980"));
        items.Add(new(77.40f, -102.61f, $"{prefix}1985"));
        items.Add(new(78.09f, -103.68f, $"{prefix}1990"));
        items.Add(new(79.09f, -105.42f, $"{prefix}1995"));
        items.Add(new(80.97f, -109.64f, $"{prefix}2000"));
        items.Add(new(83.19f, -118.24f, $"{prefix}2005"));
        items.Add(new(85.02f, -132.84f, $"{prefix}2010"));
        items.Add(new(86.31f, -160.47f, $"{prefix}2015"));
        items.Add(new(86.49f, 162.80f, $"{prefix}2020"));
        items.Add(new(85.73f, 138.65f, $"{prefix}2025"));
    }
    static void NOAA(List<Place> items, string prefix = "") {
        items.Add(new(77.95f, -103.47f, $"{prefix}1990"));
        items.Add(new(80.57f, -108.61f, $"{prefix}2000"));
        items.Add(new(86.57f, -190.39f, $"{prefix}2020"));
    }
    static void Expeditions(List<Place> items, string prefix = "") {
        items.Add(new(70, 05, -96, -46, $"{prefix}1831"));
        items.Add(new(70, 30, -96, -34, $"{prefix}1904"));
        items.Add(new(73, 54, -100, -54, $"{prefix}1948"));
        items.Add(new(75, 06, -100, -48, $"{prefix}1962"));
        items.Add(new(76, 00, -100, -36, $"{prefix}1973"));
        items.Add(new(77, 00, -102, -18, $"{prefix}1984"));
        items.Add(new(78, 18, -104, -00, $"{prefix}1994"));
        items.Add(new(81, 18, -110, -48, $"{prefix}2001"));
        items.Add(new(83, 57, -120, -43, $"{prefix}2007"));
    }
    static void Ices(List<Place> items, string prefix = "") {
        items.Add(new(-75, -100f, $"{prefix}Pig-"));
        items.Add(new(-70, -65, $"{prefix}Apen-"));
        items.Add(new(-66, 100, $"{prefix}Wilkes+"));
        items.Add(new(-75, 60, $"{prefix}Maud+"));
        items.Add(new(-80, -120, $"{prefix}MarieByrd-"));
        items.Add(new(-70, 160, $"{prefix}Totten-"));
        items.Add(new(-82, -60, $"{prefix}Kamb+"));

        items.Add(new(75, -160, $"{prefix}Chukchi-"));
        items.Add(new(75, -150, $"{prefix}Beaufort-"));
        items.Add(new(80, 90, $"{prefix}Center-"));
        items.Add(new(75, 50, $"{prefix}Kara-"));
        items.Add(new(70, 135, $"{prefix}Laptev-"));
        items.Add(new(75, -90, $"{prefix}Lincoln-"));
        items.Add(new(80, -60, $"{prefix}GreenlandSea-"));
        items.Add(new(70, -20, $"{prefix}Barents-"));
    }
    static void Snippet(List<Place> items, string prefix = "") {
        items.Add(new(0f, 0f, $"{prefix}"));
    }
}
