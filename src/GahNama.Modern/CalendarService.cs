using System.Globalization;
using System.IO;
using System.Text.Json;

namespace GahNama.Modern;

internal sealed class CalendarService
{
    private static readonly TimeZoneInfo TehranTimeZone = ResolveTehranTimeZone();
    public PersianCalendar Persian { get; } = new();
    private readonly HijriCalendar hijri = new();
    private readonly Dictionary<string, List<string>> events = new(StringComparer.Ordinal);
    private readonly HashSet<string> holidays = new(StringComparer.Ordinal);

    public CalendarService()
    {
        LoadEvents(Path.Combine(AppContext.BaseDirectory, "ImportantDates.json"));
        LoadHolidays(Path.Combine(AppContext.BaseDirectory, "Holidays.json"));
    }

    public int Year(DateTime date) => Persian.GetYear(date);
    public int Month(DateTime date) => Persian.GetMonth(date);
    public int Day(DateTime date) => Persian.GetDayOfMonth(date);
    public int DayOfYear(DateTime date) => Persian.GetDayOfYear(date);

    public static DateTime TehranNow => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TehranTimeZone);
    public static TimeSpan TehranUtcOffset(DateTime date) => TehranTimeZone.GetUtcOffset(date);

    public DateTime FromPersian(int year, int month, int day) =>
        Persian.ToDateTime(year, month, day, 0, 0, 0, 0);

    public DateTime ShiftPersianMonth(DateTime date, int offset)
    {
        int absoluteMonth = (Year(date) * 12) + (Month(date) - 1) + offset;
        int year = Math.DivRem(absoluteMonth, 12, out int zeroBasedMonth);
        if (zeroBasedMonth < 0)
        {
            zeroBasedMonth += 12;
            year--;
        }
        return FromPersian(year, zeroBasedMonth + 1, 1);
    }

    public string Key(DateTime date) => $"{Year(date):0000}/{Month(date):00}/{Day(date):00}";
    public string Key(int year, int month, int day) => $"{year:0000}/{month:00}/{day:00}";

    public IReadOnlyList<string> EventsFor(int year, int month, int day) =>
        events.TryGetValue(Key(year, month, day), out var list) ? list : Array.Empty<string>();

    public bool IsHoliday(int year, int month, int day) => holidays.Contains(Key(year, month, day));

    public List<CalendarEventInfo> Upcoming(DateTime from, int count)
    {
        var result = new List<CalendarEventInfo>();
        for (int offset = 0; offset <= 400 && result.Count < count; offset++)
        {
            DateTime date = from.Date.AddDays(offset);
            string key = Key(date);
            if (!events.TryGetValue(key, out var titles)) continue;
            foreach (string title in titles)
            {
                result.Add(new CalendarEventInfo
                {
                    Date = date,
                    PersianDate = ToPersianDigits(key),
                    Title = title,
                    IsHoliday = holidays.Contains(key),
                    DaysAway = offset
                });
                if (result.Count == count) break;
            }
        }
        return result;
    }

    public string LongPersianDate(DateTime date) => ToPersianDigits(
        $"{DayName(date)}، {Day(date)} {MonthName(Month(date))} {Year(date)}");

    public string GregorianDate(DateTime date) => ToPersianDigits(
        $"{date.Day} {GregorianMonthName(date.Month)} {date.Year}");

    public string HijriDate(DateTime date) => ToPersianDigits(
        $"{hijri.GetDayOfMonth(date)} {HijriMonthName(hijri.GetMonth(date))} {hijri.GetYear(date)}");

    public static string DayName(DateTime date) => date.DayOfWeek switch
    {
        DayOfWeek.Saturday => "شنبه",
        DayOfWeek.Sunday => "یکشنبه",
        DayOfWeek.Monday => "دوشنبه",
        DayOfWeek.Tuesday => "سه‌شنبه",
        DayOfWeek.Wednesday => "چهارشنبه",
        DayOfWeek.Thursday => "پنجشنبه",
        DayOfWeek.Friday => "جمعه",
        _ => string.Empty
    };

    public static string MonthName(int month) => new[]
    {
        "", "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
        "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
    }[Math.Clamp(month, 0, 12)];

    public static string GregorianMonthName(int month) => new[]
    {
        "", "ژانویه", "فوریه", "مارس", "آوریل", "مه", "ژوئن",
        "ژوئیه", "اوت", "سپتامبر", "اکتبر", "نوامبر", "دسامبر"
    }[Math.Clamp(month, 0, 12)];

    public static string HijriMonthName(int month) => new[]
    {
        "", "محرم", "صفر", "ربیع‌الاول", "ربیع‌الثانی", "جمادی‌الاول", "جمادی‌الثانی",
        "رجب", "شعبان", "رمضان", "شوال", "ذی‌القعده", "ذی‌الحجه"
    }[Math.Clamp(month, 0, 12)];

    public static string ToPersianDigits(string value)
    {
        const string latin = "0123456789";
        const string persian = "۰۱۲۳۴۵۶۷۸۹";
        for (int i = 0; i < latin.Length; i++) value = value.Replace(latin[i], persian[i]);
        return value;
    }

    private static TimeZoneInfo ResolveTehranTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time"); }
        catch (TimeZoneNotFoundException)
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran"); }
            catch (TimeZoneNotFoundException) { return TimeZoneInfo.Local; }
        }
    }

    private void LoadEvents(string file)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
            foreach (JsonProperty year in document.RootElement.EnumerateObject())
            foreach (JsonElement item in year.Value.EnumerateArray())
            {
                string? date = item.TryGetProperty("date", out var d) ? d.GetString() : null;
                string? title = item.TryGetProperty("event", out var e) ? e.GetString() : null;
                if (string.IsNullOrWhiteSpace(date) || string.IsNullOrWhiteSpace(title)) continue;
                if (!events.TryGetValue(date, out var list)) events[date] = list = new List<string>();
                list.Add(title);
            }
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading ImportantDates.json", exception);
        }
    }

    private void LoadHolidays(string file)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
            foreach (JsonProperty year in document.RootElement.EnumerateObject())
            foreach (JsonElement item in year.Value.EnumerateArray())
            {
                string? date = item.TryGetProperty("date", out var d) ? d.GetString() : null;
                if (!string.IsNullOrWhiteSpace(date)) holidays.Add(date);
            }
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading Holidays.json", exception);
        }
    }
}
