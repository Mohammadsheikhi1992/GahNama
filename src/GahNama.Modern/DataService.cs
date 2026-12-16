using System.Text.Json;
using System.IO;
using System.Text;

namespace GahNama.Modern;

internal static class DataService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly object SaveLock = new();
    private static readonly string DataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GahNama");
    private static readonly string StateFile = Path.Combine(DataFolder, "state.json");
    private static readonly string PreviousStateFile = Path.Combine(DataFolder, "modern-dashboard.json");
    private static readonly string LegacyStateFile = Path.Combine(DataFolder, "dashboard.json");

    public static UserState Load()
    {
        try
        {
            if (!File.Exists(StateFile)) return MigrateExistingState();
            return Normalize(JsonSerializer.Deserialize<UserState>(File.ReadAllText(StateFile), JsonOptions));
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading user state", exception);
            return new UserState();
        }
    }

    private static UserState MigrateExistingState()
    {
        if (File.Exists(PreviousStateFile))
        {
            try
            {
                UserState migrated = Normalize(JsonSerializer.Deserialize<UserState>(File.ReadAllText(PreviousStateFile), JsonOptions));
                Save(migrated);
                return migrated;
            }
            catch (Exception exception)
            {
                DiagnosticsService.Write("Migrating previous user state", exception);
            }
        }

        if (!File.Exists(LegacyStateFile)) return new UserState();

        try
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(LegacyStateFile));
            var result = new UserState();
            if (document.RootElement.TryGetProperty("QuickNote", out var note))
                result.QuickNote = note.GetString() ?? string.Empty;

            if (document.RootElement.TryGetProperty("Tasks", out var tasks))
            foreach (JsonElement item in tasks.EnumerateArray())
            {
                result.Tasks.Add(new UserTaskItem
                {
                    Title = item.TryGetProperty("Text", out var text) ? text.GetString() ?? string.Empty : string.Empty,
                    IsDone = item.TryGetProperty("Done", out var done) && done.GetBoolean(),
                    CreatedAt = item.TryGetProperty("CreatedAt", out var created) && created.TryGetDateTime(out var date)
                        ? date
                        : DateTime.Now
                });
            }
            Save(result);
            return result;
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Migrating legacy user state", exception);
            return new UserState();
        }
    }

    public static void Save(UserState state)
    {
        try
        {
            lock (SaveLock)
            {
                Directory.CreateDirectory(DataFolder);
                string temporaryFile = StateFile + ".tmp";
                string json = JsonSerializer.Serialize(Normalize(state), JsonOptions);
                File.WriteAllText(temporaryFile, json, new UTF8Encoding(false));
                File.Move(temporaryFile, StateFile, true);
            }
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Saving user state", exception);
        }
    }

    private static UserState Normalize(UserState? state)
    {
        state ??= new UserState();
        state.QuickNote ??= string.Empty;
        state.Theme = state.Theme == ThemeService.Dark ? ThemeService.Dark : ThemeService.Light;
        state.PrayerCityKey = string.IsNullOrWhiteSpace(state.PrayerCityKey) ? "تهران|تهران" : state.PrayerCityKey;
        state.RadioCategory = state.RadioCategory == RadioStationService.Provincial
            ? RadioStationService.Provincial
            : RadioStationService.National;
        state.RadioProvince = string.IsNullOrWhiteSpace(state.RadioProvince) ? "البرز" : state.RadioProvince;
        state.RadioVolume = Math.Clamp(state.RadioVolume, 0, 1);
        if (state.RadioStationId <= 0) state.RadioStationId = 11;
        state.Tasks ??= new System.Collections.ObjectModel.ObservableCollection<UserTaskItem>();
        return state;
    }
}
