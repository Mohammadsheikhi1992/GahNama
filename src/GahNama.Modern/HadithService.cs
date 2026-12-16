using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GahNama.Modern;

internal sealed class DailyWisdom
{
    [JsonPropertyName("number")]
    public int Number { get; init; }

    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    [JsonPropertyName("meaning")]
    public string Meaning { get; init; } = string.Empty;

    public string Source => $"نهج‌البلاغه، حکمت {CalendarService.ToPersianDigits(Number.ToString())}";
}

internal sealed class HadithService
{
    private readonly IReadOnlyList<DailyWisdom> wisdoms;

    public HadithService()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "ImamAliWisdom.json");
        try
        {
            wisdoms = JsonSerializer.Deserialize<List<DailyWisdom>>(File.ReadAllText(path))
                ?.Where(item => item.Number > 0 && !string.IsNullOrWhiteSpace(item.Text)).ToList()
                ?? new List<DailyWisdom>();
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading ImamAliWisdom.json", exception);
            wisdoms = Array.Empty<DailyWisdom>();
        }
    }

    public int Count => wisdoms.Count;

    public DailyWisdom ForDate(DateTime date)
    {
        if (wisdoms.Count == 0)
        {
            return new DailyWisdom
            {
                Number = 71,
                Text = "هرگاه عقل کامل‌تر شود، سخن کمتر می‌شود.",
                Meaning = "فرد خردمند پیش از سخن گفتن می‌اندیشد."
            };
        }

        long dayNumber = (date.Date - new DateTime(2025, 1, 1)).Days;
        int normalizedDay = (int)((dayNumber % wisdoms.Count + wisdoms.Count) % wisdoms.Count);
        int index = (normalizedDay * 17 + 11) % wisdoms.Count;
        return wisdoms[index];
    }
}
