using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GahNama.Modern;

internal sealed class IranCity
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("province")]
    public string Province { get; init; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    public string Key => $"{Province}|{Name}";
    public string DisplayName => Name == Province ? Name : $"{Name}، {Province}";
}

internal sealed class IranCityService
{
    private readonly List<IranCity> cities;
    private static readonly IranCity TehranFallback = new()
    {
        Name = "تهران",
        Province = "تهران",
        Latitude = 35.6892,
        Longitude = 51.3890
    };

    public IranCityService()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "IranCities.json");
            cities = JsonSerializer.Deserialize<List<IranCity>>(File.ReadAllText(path))
                ?.Where(city => !string.IsNullOrWhiteSpace(city.Name) &&
                               city.Latitude is >= 24 and <= 41 && city.Longitude is >= 43 and <= 64)
                .OrderBy(city => city.Province).ThenBy(city => city.Name).ToList()
                ?? new List<IranCity>();
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading IranCities.json", exception);
            cities = new List<IranCity>();
        }
    }

    public int Count => cities.Count;
    public IReadOnlyList<IranCity> All => cities;
    public IReadOnlyList<string> Provinces => cities
        .Select(city => city.Province)
        .Distinct(StringComparer.CurrentCulture)
        .OrderBy(province => province, StringComparer.CurrentCulture)
        .ToList();

    public IReadOnlyList<IranCity> CitiesForProvince(string? province)
    {
        if (string.IsNullOrWhiteSpace(province)) return Array.Empty<IranCity>();
        return cities.Where(city => city.Province.Equals(province, StringComparison.Ordinal))
            .OrderBy(city => city.Name, StringComparer.CurrentCulture)
            .ToList();
    }

    public IranCity Find(string? key)
    {
        if (string.IsNullOrWhiteSpace(key)) return Tehran();
        return cities.FirstOrDefault(city => city.Key.Equals(key, StringComparison.Ordinal)) ?? Tehran();
    }

    public IReadOnlyList<IranCity> Search(string? query)
    {
        string normalized = Normalize(query ?? string.Empty);
        if (normalized.Length == 0) return cities;
        return cities.Where(city =>
                Normalize(city.Name).Contains(normalized, StringComparison.Ordinal) ||
                Normalize(city.Province).Contains(normalized, StringComparison.Ordinal))
            .OrderBy(city => Normalize(city.Name).StartsWith(normalized, StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(city => city.Name)
            .ToList();
    }

    private IranCity Tehran() => cities.FirstOrDefault(city => city.Name == "تهران" && city.Province == "تهران") ?? TehranFallback;

    private static string Normalize(string value) => value.Trim()
        .Replace('ي', 'ی').Replace('ك', 'ک').Replace("‌", string.Empty).Replace(" ", string.Empty);
}

internal sealed record PrayerTimes(TimeSpan Fajr, TimeSpan Sunrise, TimeSpan Dhuhr, TimeSpan Sunset, TimeSpan Maghrib);

internal sealed class PrayerTimesService
{
    public const string MethodName = "مؤسسه ژئوفیزیک دانشگاه تهران";
    public const string CalculationNote = "محاسبه آفلاین بر اساس مختصات دقیق شهر";
    private const double FajrAngle = 17.7;
    private const double MaghribAngle = 4.5;
    private double latitude;
    private double longitude;
    private double julianDate;

    public PrayerTimes Calculate(DateTime date, IranCity city)
    {
        latitude = city.Latitude;
        longitude = city.Longitude;
        julianDate = JulianDate(date.Year, date.Month, date.Day) - longitude / (15.0 * 24.0);

        double fajr = SunAngleTime(FajrAngle, 5, beforeNoon: true);
        double sunrise = SunAngleTime(0.833, 6, beforeNoon: true);
        double dhuhr = MidDay(12);
        double sunset = SunAngleTime(0.833, 18, beforeNoon: false);
        double maghrib = SunAngleTime(MaghribAngle, 18, beforeNoon: false);
        double adjustment = CalendarService.TehranUtcOffset(date).TotalHours - longitude / 15.0;

        return new PrayerTimes(
            ToTimeSpan(fajr + adjustment),
            ToTimeSpan(sunrise + adjustment),
            ToTimeSpan(dhuhr + adjustment),
            ToTimeSpan(sunset + adjustment),
            ToTimeSpan(maghrib + adjustment));
    }

    public static string Format(TimeSpan time) => CalendarService.ToPersianDigits($"{time.Hours:00}:{time.Minutes:00}");

    private double MidDay(double time)
    {
        var position = SunPosition(julianDate + time / 24.0);
        return FixHour(12 - position.Equation);
    }

    private double SunAngleTime(double angle, double time, bool beforeNoon)
    {
        (double declination, _) = SunPosition(julianDate + time / 24.0);
        double noon = MidDay(time);
        double numerator = -Sin(angle) - Sin(declination) * Sin(latitude);
        double denominator = Cos(declination) * Cos(latitude);
        double ratio = Math.Clamp(numerator / denominator, -1.0, 1.0);
        double difference = Acos(ratio) / 15.0;
        return noon + (beforeNoon ? -difference : difference);
    }

    private static (double Declination, double Equation) SunPosition(double julian)
    {
        double days = julian - 2451545.0;
        double meanAnomaly = FixAngle(357.529 + 0.98560028 * days);
        double meanLongitude = FixAngle(280.459 + 0.98564736 * days);
        double eclipticLongitude = FixAngle(meanLongitude + 1.915 * Sin(meanAnomaly) + 0.020 * Sin(2 * meanAnomaly));
        double obliquity = 23.439 - 0.00000036 * days;
        double rightAscension = Atan2(Cos(obliquity) * Sin(eclipticLongitude), Cos(eclipticLongitude)) / 15.0;
        rightAscension = FixHour(rightAscension);
        double equation = meanLongitude / 15.0 - rightAscension;
        double declination = Asin(Sin(obliquity) * Sin(eclipticLongitude));
        return (declination, equation);
    }

    private static double JulianDate(int year, int month, int day)
    {
        if (month <= 2) { year--; month += 12; }
        int century = year / 100;
        int correction = 2 - century + century / 4;
        return Math.Floor(365.25 * (year + 4716)) + Math.Floor(30.6001 * (month + 1)) + day + correction - 1524.5;
    }

    private static TimeSpan ToTimeSpan(double hours)
    {
        hours = FixHour(hours);
        int totalMinutes = (int)Math.Round(hours * 60, MidpointRounding.AwayFromZero) % (24 * 60);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    private static double FixAngle(double angle) => Fix(angle, 360);
    private static double FixHour(double hour) => Fix(hour, 24);
    private static double Fix(double value, double range) => value - range * Math.Floor(value / range);
    private static double Sin(double degrees) => Math.Sin(DegreesToRadians(degrees));
    private static double Cos(double degrees) => Math.Cos(DegreesToRadians(degrees));
    private static double Asin(double value) => RadiansToDegrees(Math.Asin(value));
    private static double Acos(double value) => RadiansToDegrees(Math.Acos(value));
    private static double Atan2(double y, double x) => RadiansToDegrees(Math.Atan2(y, x));
    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
    private static double RadiansToDegrees(double radians) => radians * 180.0 / Math.PI;
}
