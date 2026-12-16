using System.Windows.Media;

namespace GahNama.Modern;

internal static class ThemeService
{
    public const string Light = "Light";
    public const string Dark = "Dark";

    public static bool IsDark { get; private set; }

    public static void Apply(string? themeName)
    {
        IsDark = string.Equals(themeName, Dark, StringComparison.OrdinalIgnoreCase);
        SetBrush("BrandBrush", IsDark ? "#746BFA" : "#5B50E6");
        SetBrush("BrandDarkBrush", IsDark ? "#D4D0FF" : "#3D35B5");
        SetBrush("SuccessBrush", IsDark ? "#4CD4A8" : "#079669");
        SetBrush("DangerBrush", IsDark ? "#FF7377" : "#E5484D");
        SetBrush("PageBrush", IsDark ? "#0C1322" : "#F4F6FA");
        SetBrush("InkBrush", IsDark ? "#F6F8FC" : "#162033");
        SetBrush("MutedBrush", IsDark ? "#A7B0C0" : "#687386");
        SetBrush("LineBrush", IsDark ? "#2A3548" : "#E5E9F0");
        SetBrush("CardBrush", IsDark ? "#141E30" : "#FFFFFF");
        SetBrush("InputBrush", IsDark ? "#1C273B" : "#F8FAFC");
        SetBrush("SoftBrandBrush", IsDark ? "#2D2A66" : "#EFEEFF");
        SetBrush("HolidaySoftBrush", IsDark ? "#3A2029" : "#FFF0F1");
        SetBrush("HoverBrush", IsDark ? "#253147" : "#F1F3F8");
    }

    private static void SetBrush(string key, string color)
    {
        if (System.Windows.Application.Current == null) return;
        var parsed = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color);
        System.Windows.Application.Current.Resources[key] = new SolidColorBrush(parsed);
    }
}
