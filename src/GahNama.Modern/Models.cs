using System.Collections.ObjectModel;

namespace GahNama.Modern;

public sealed class UserTaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public sealed class UserState
{
    public string QuickNote { get; set; } = string.Empty;
    public string Theme { get; set; } = "Light";
    public string PrayerCityKey { get; set; } = "تهران|تهران";
    public int RadioStationId { get; set; } = 11;
    public string RadioCategory { get; set; } = RadioStationService.National;
    public string RadioProvince { get; set; } = "تهران";
    public double RadioVolume { get; set; } = 0.65;
    public ObservableCollection<UserTaskItem> Tasks { get; set; } = new();
}

public sealed class CalendarEventInfo
{
    public DateTime Date { get; init; }
    public string PersianDate { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public bool IsHoliday { get; init; }
    public int DaysAway { get; init; }
}
