using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Forms = System.Windows.Forms;

namespace GahNama.Modern;

public partial class App : System.Windows.Application
{
    private Forms.NotifyIcon? trayIcon;
    private readonly CalendarService calendar = new();
    private readonly IranCityService cityService = new();
    private readonly RadioStationService radioStationService = new();
    private RadioPlayerService? radioPlayerService;
    private TrayCalendarWindow? trayCalendarWindow;
    private SettingsPopupWindow? settingsPopupWindow;
    private CityPickerWindow? cityPickerWindow;
    private RadioWidgetWindow? radioWidgetWindow;
    private Icon? trayDayIcon;
    private System.Windows.Threading.DispatcherTimer? trayDateTimer;
    private int renderedPersianDay = -1;
    private Mutex? instanceMutex;
    private EventWaitHandle? showSignal;
    private RegisteredWaitHandle? showSignalRegistration;
    private bool ownsInstanceMutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        RegisterDiagnostics();
        ThemeService.Apply(DataService.Load().Theme);

        bool utilityRun = e.Args.Any(arg =>
            arg.Equals("--render-tray-icon", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--render-widget", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--render-settings", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--render-info", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--product-info", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--render-city-picker", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--render-radio", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--radio-test", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));
        if (!utilityRun && !AcquireSingleInstance())
        {
            Shutdown(0);
            return;
        }

        int productInfoIndex = Array.FindIndex(e.Args, x => x.Equals("--product-info", StringComparison.OrdinalIgnoreCase));
        if (productInfoIndex >= 0)
        {
            ProductInfoSection section = productInfoIndex + 1 < e.Args.Length &&
                                         Enum.TryParse(e.Args[productInfoIndex + 1], true, out ProductInfoSection parsed)
                ? parsed : ProductInfoSection.Product;
            var info = new ProductInfoWindow(section);
            info.Closed += (_, _) => Shutdown(0);
            info.Show();
            return;
        }

        int radioRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-radio", StringComparison.OrdinalIgnoreCase));
        if (radioRenderIndex >= 0 && radioRenderIndex + 1 < e.Args.Length)
        {
            int themeIndex = Array.FindIndex(e.Args, x => x.Equals("--theme", StringComparison.OrdinalIgnoreCase));
            if (themeIndex >= 0 && themeIndex + 1 < e.Args.Length)
                ThemeService.Apply(e.Args[themeIndex + 1]);
            var radio = new RadioWidgetWindow(radioStationService, RadioPlayer);
            int categoryIndex = Array.FindIndex(e.Args, x => x.Equals("--category", StringComparison.OrdinalIgnoreCase));
            string? renderCategory = categoryIndex >= 0 && categoryIndex + 1 < e.Args.Length ? e.Args[categoryIndex + 1] : null;
            radio.PrepareForRender(renderCategory);
            radio.Show();
            radio.UpdateLayout();
            WaitForVisualStability(radio, 250);
            radio.UpdateLayout();
            RenderWindow(radio, e.Args[radioRenderIndex + 1]);
            radio.ForceClose();
            Shutdown(0);
            return;
        }

        int infoRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-info", StringComparison.OrdinalIgnoreCase));
        if (infoRenderIndex >= 0 && infoRenderIndex + 1 < e.Args.Length)
        {
            int themeIndex = Array.FindIndex(e.Args, x => x.Equals("--theme", StringComparison.OrdinalIgnoreCase));
            if (themeIndex >= 0 && themeIndex + 1 < e.Args.Length) ThemeService.Apply(e.Args[themeIndex + 1]);
            int topicIndex = Array.FindIndex(e.Args, x => x.Equals("--topic", StringComparison.OrdinalIgnoreCase));
            ProductInfoSection section = topicIndex >= 0 && topicIndex + 1 < e.Args.Length &&
                                         Enum.TryParse(e.Args[topicIndex + 1], true, out ProductInfoSection parsed)
                ? parsed : ProductInfoSection.Product;
            var info = new ProductInfoWindow(section);
            info.PrepareForRender(section);
            info.Show();
            info.UpdateLayout();
            WaitForVisualStability(info, 250);
            info.UpdateLayout();
            RenderWindow(info, e.Args[infoRenderIndex + 1]);
            info.Close();
            Shutdown(0);
            return;
        }

        int radioTestIndex = Array.FindIndex(e.Args, x => x.Equals("--radio-test", StringComparison.OrdinalIgnoreCase));
        if (radioTestIndex >= 0)
        {
            string? failure = null;
            RadioPlayer.SetVolume(0);
            RadioPlayer.Failed += message => failure = message;
            string stationList = radioTestIndex + 1 < e.Args.Length ? e.Args[radioTestIndex + 1] : "11";
            int sustainIndex = Array.FindIndex(e.Args, x => x.Equals("--sustain", StringComparison.OrdinalIgnoreCase));
            int sustainSeconds = sustainIndex >= 0 && sustainIndex + 1 < e.Args.Length &&
                                 int.TryParse(e.Args[sustainIndex + 1], out int requestedSustain)
                ? Math.Clamp(requestedSustain, 0, 900)
                : 0;
            RadioWidgetWindow? lifecycleWidget = null;
            if (sustainSeconds > 0)
            {
                lifecycleWidget = new RadioWidgetWindow(radioStationService, RadioPlayer);
                lifecycleWidget.PrepareForRender();
                lifecycleWidget.Show();
                lifecycleWidget.UpdateLayout();
                lifecycleWidget.Hide();
            }
            int[] stationIds = stationList.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(value => int.TryParse(value.Trim(), out int id) ? id : -1)
                .ToArray();
            bool success = stationIds.Length > 0;
            foreach (int stationId in stationIds)
            {
                RadioStation station = radioStationService.Find(stationId);
                if (station.Id != stationId) { success = false; break; }
                failure = null;
                _ = RadioPlayer.TuneAsync(station, playTuningSound: false);
                bool finished = WaitForCondition(
                    () => RadioPlayer.IsPlaying || !string.IsNullOrWhiteSpace(failure),
                    TimeSpan.FromSeconds(20));
                if (finished && RadioPlayer.IsPlaying)
                {
                    if (sustainSeconds > 0)
                    {
                        long startingSegments = RadioPlayer.DecodedSegmentCount;
                        long startingOutputPosition = RadioPlayer.OutputPositionBytes;
                        bool interrupted = WaitForCondition(
                            () => !RadioPlayer.IsPlaying || !string.IsNullOrWhiteSpace(failure),
                            TimeSpan.FromSeconds(sustainSeconds));
                        long addedSegments = RadioPlayer.DecodedSegmentCount - startingSegments;
                        long endingOutputPosition = RadioPlayer.OutputPositionBytes;
                        bool outputAdvanced = endingOutputPosition != startingOutputPosition;
                        if (!interrupted && RadioPlayer.IsPlaying && addedSegments >= 2 && outputAdvanced) continue;
                        success = false;
                        DiagnosticsService.Write(
                            $"Sustained official radio playback self-test ({stationId})",
                            new InvalidOperationException(
                                failure ?? $"Playback continuity failed after {sustainSeconds} seconds; " +
                                $"{addedSegments} new segments decoded; audio output advanced: {outputAdvanced}."));
                        break;
                    }
                    continue;
                }
                success = false;
                DiagnosticsService.Write(
                    $"Official radio playback self-test ({stationId})",
                    new InvalidOperationException(failure ?? "Radio playback timed out."));
                break;
            }
            lifecycleWidget?.ForceClose();
            Shutdown(success ? 0 : 3);
            return;
        }

        int trayRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-tray-icon", StringComparison.OrdinalIgnoreCase));
        if (trayRenderIndex >= 0 && trayRenderIndex + 1 < e.Args.Length)
        {
            int day = calendar.Day(CalendarService.TehranNow);
            using Icon icon = CreateDayIcon(day);
            using Bitmap preview = icon.ToBitmap();
            preview.Save(e.Args[trayRenderIndex + 1], ImageFormat.Png);
            Shutdown(0);
            return;
        }

        int widgetRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-widget", StringComparison.OrdinalIgnoreCase));
        if (widgetRenderIndex >= 0 && widgetRenderIndex + 1 < e.Args.Length)
        {
            int themeIndex = Array.FindIndex(e.Args, x => x.Equals("--theme", StringComparison.OrdinalIgnoreCase));
            if (themeIndex >= 0 && themeIndex + 1 < e.Args.Length)
                ThemeService.Apply(e.Args[themeIndex + 1]);
            DateTime? previewDate = null;
            int dateIndex = Array.FindIndex(e.Args, x => x.Equals("--date", StringComparison.OrdinalIgnoreCase));
            if (dateIndex >= 0 && dateIndex + 1 < e.Args.Length)
            {
                string[] parts = e.Args[dateIndex + 1].Split('/', '-', '.');
                if (parts.Length == 3 && int.TryParse(parts[0], out int year) &&
                    int.TryParse(parts[1], out int month) && int.TryParse(parts[2], out int day))
                    previewDate = calendar.FromPersian(year, month, day);
            }
            var widget = new TrayCalendarWindow(cityService);
            widget.PrepareForRender(previewDate);
            widget.Show();
            widget.UpdateLayout();
            WaitForVisualStability(widget, 250);
            widget.UpdateLayout();
            RenderWindow(widget, e.Args[widgetRenderIndex + 1]);
            widget.ForceClose();
            Shutdown(0);
            return;
        }

        int cityPickerRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-city-picker", StringComparison.OrdinalIgnoreCase));
        if (cityPickerRenderIndex >= 0 && cityPickerRenderIndex + 1 < e.Args.Length)
        {
            int themeIndex = Array.FindIndex(e.Args, x => x.Equals("--theme", StringComparison.OrdinalIgnoreCase));
            if (themeIndex >= 0 && themeIndex + 1 < e.Args.Length)
                ThemeService.Apply(e.Args[themeIndex + 1]);
            var picker = new CityPickerWindow(cityService);
            picker.PrepareForRender(DataService.Load().PrayerCityKey);
            picker.Show();
            picker.UpdateLayout();
            WaitForVisualStability(picker, 250);
            picker.UpdateLayout();
            RenderWindow(picker, e.Args[cityPickerRenderIndex + 1]);
            picker.ForceClose();
            Shutdown(0);
            return;
        }

        int settingsRenderIndex = Array.FindIndex(e.Args, x => x.Equals("--render-settings", StringComparison.OrdinalIgnoreCase));
        if (settingsRenderIndex >= 0 && settingsRenderIndex + 1 < e.Args.Length)
        {
            int themeIndex = Array.FindIndex(e.Args, x => x.Equals("--theme", StringComparison.OrdinalIgnoreCase));
            string? previewTheme = null;
            if (themeIndex >= 0 && themeIndex + 1 < e.Args.Length)
            {
                previewTheme = e.Args[themeIndex + 1];
                ThemeService.Apply(previewTheme);
            }
            var settings = new SettingsPopupWindow();
            settings.PrepareForRender(previewTheme);
            settings.Show();
            settings.UpdateLayout();
            WaitForVisualStability(settings, 250);
            settings.UpdateLayout();
            RenderWindow(settings, e.Args[settingsRenderIndex + 1]);
            settings.ForceClose();
            Shutdown(0);
            return;
        }

        if (e.Args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase))
        {
            var calendar = new CalendarService();
            _ = calendar.LongPersianDate(DateTime.Today);
            DateTime esfand = calendar.FromPersian(1404, 12, 1);
            DateTime farvardin = calendar.ShiftPersianMonth(esfand, 1);
            if (calendar.Year(farvardin) != 1405 || calendar.Month(farvardin) != 1)
                throw new InvalidOperationException("Persian month navigation self-test failed.");
            DateTime previous = calendar.ShiftPersianMonth(farvardin, -1);
            if (calendar.Year(previous) != 1404 || calendar.Month(previous) != 12)
                throw new InvalidOperationException("Reverse Persian month navigation self-test failed.");
            if (string.IsNullOrWhiteSpace(calendar.GregorianDate(DateTime.Today)) ||
                string.IsNullOrWhiteSpace(calendar.HijriDate(DateTime.Today)))
                throw new InvalidOperationException("Equivalent calendar self-test failed.");
            var hadithService = new HadithService();
            if (hadithService.Count != 31)
                throw new InvalidOperationException("Daily wisdom data self-test failed.");
            var sources = new HashSet<string>();
            for (int offset = 0; offset < 31; offset++)
                sources.Add(hadithService.ForDate(new DateTime(2026, 1, 1).AddDays(offset)).Source);
            if (sources.Count != 31)
                throw new InvalidOperationException("Daily wisdom rotation self-test failed.");
            if (cityService.Count < 1100)
                throw new InvalidOperationException($"Iran city data self-test failed: {cityService.Count} cities loaded.");
            if (cityService.Provinces.Count != 31 || cityService.CitiesForProvince("تهران").Count == 0)
                throw new InvalidOperationException("Province/city hierarchy self-test failed.");
            if (radioStationService.All.Count != 56 ||
                radioStationService.ForCategory(RadioStationService.National).Count != 19 ||
                radioStationService.ForCategory(RadioStationService.Provincial).Count != 37)
                throw new InvalidOperationException("Official Iranian radio station data self-test failed.");
            if (radioStationService.ProvincialRegions.Count != 30 ||
                radioStationService.ForCategory(RadioStationService.Provincial).Any(station => string.IsNullOrWhiteSpace(station.Province)))
                throw new InvalidOperationException("Provincial radio hierarchy self-test failed.");
            IranCity tehran = cityService.Find("تهران|تهران");
            PrayerTimes prayerTimes = new PrayerTimesService().Calculate(new DateTime(2026, 11, 1), tehran);
            if (!(prayerTimes.Fajr < prayerTimes.Sunrise &&
                  prayerTimes.Sunrise < prayerTimes.Dhuhr &&
                  prayerTimes.Dhuhr < prayerTimes.Sunset &&
                  prayerTimes.Sunset < prayerTimes.Maghrib))
                throw new InvalidOperationException("Prayer time ordering self-test failed.");
            if (PrayerTimesService.Format(prayerTimes.Fajr) != "۰۵:۰۱" ||
                PrayerTimesService.Format(prayerTimes.Sunrise) != "۰۶:۲۶" ||
                PrayerTimesService.Format(prayerTimes.Dhuhr) != "۱۱:۴۸" ||
                PrayerTimesService.Format(prayerTimes.Sunset) != "۱۷:۰۹" ||
                PrayerTimesService.Format(prayerTimes.Maghrib) != "۱۷:۲۸")
                throw new InvalidOperationException("Prayer time reference self-test failed.");
            PrayerTimes avinyReferenceDate = new PrayerTimesService().Calculate(new DateTime(2026, 11, 9), tehran);
            if (!WithinMinutes(avinyReferenceDate.Fajr, new TimeSpan(5, 8, 27), 3) ||
                !WithinMinutes(avinyReferenceDate.Sunrise, new TimeSpan(6, 34, 20), 3) ||
                !WithinMinutes(avinyReferenceDate.Dhuhr, new TimeSpan(11, 48, 12), 3) ||
                !WithinMinutes(avinyReferenceDate.Sunset, new TimeSpan(17, 2, 4), 3) ||
                !WithinMinutes(avinyReferenceDate.Maghrib, new TimeSpan(17, 21, 10), 3))
                throw new InvalidOperationException("Prayer time Aviny comparison self-test failed.");
            _ = DataService.Load();
            Shutdown(0);
            return;
        }

        CreateTrayIcon();
        if (e.Args.Contains("--background", StringComparer.OrdinalIgnoreCase))
            return;
        OpenCalendarWidget();
    }

    private void RegisterDiagnostics()
    {
        DispatcherUnhandledException += (_, args) =>
            DiagnosticsService.Write("DispatcherUnhandledException", args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
                DiagnosticsService.Write("AppDomainUnhandledException", exception);
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            DiagnosticsService.Write("UnobservedTaskException", args.Exception);
            args.SetObserved();
        };
    }

    private bool AcquireSingleInstance()
    {
        const string mutexName = @"Local\GahNama.Application.Singleton.v1";
        const string signalName = @"Local\GahNama.Application.ShowWidget.v1";
        instanceMutex = new Mutex(true, mutexName, out bool createdNew);
        if (!createdNew)
        {
            instanceMutex.Dispose();
            instanceMutex = null;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    using EventWaitHandle existingSignal = EventWaitHandle.OpenExisting(signalName);
                    existingSignal.Set();
                    break;
                }
                catch (WaitHandleCannotBeOpenedException)
                {
                    Thread.Sleep(50);
                }
            }
            return false;
        }

        ownsInstanceMutex = true;
        showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, signalName);
        showSignalRegistration = ThreadPool.RegisterWaitForSingleObject(
            showSignal,
            (_, timedOut) => { if (!timedOut) Dispatcher.BeginInvoke(OpenCalendarWidget); },
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);
        return true;
    }

    private void CreateTrayIcon()
    {
        trayIcon = new Forms.NotifyIcon
        {
            Text = "گاه‌نما | تقویم شمسی و مناسبت‌ها"
        };
        UpdateTrayDayIcon();
        trayIcon.Visible = true;
        trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == Forms.MouseButtons.Left) ToggleCalendarWidget();
        };

        var menu = new Forms.ContextMenuStrip { RightToLeft = Forms.RightToLeft.Yes };
        menu.Items.Add("باز کردن ویجت", null, (_, _) => OpenCalendarWidget());
        menu.Items.Add("رادیو گاه‌نما", null, (_, _) => ShowRadioWidget());
        menu.Items.Add("انتخاب شهر اوقات شرعی", null, (_, _) => ShowCityPicker());
        menu.Items.Add("تنظیمات و درباره", null, (_, _) => ShowSettingsPopup());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("خروج", null, (_, _) => ExitApplication());
        trayIcon.ContextMenuStrip = menu;

        trayDateTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        trayDateTimer.Tick += (_, _) => UpdateTrayDayIcon();
        trayDateTimer.Start();
    }

    private void ToggleCalendarWidget()
    {
        if (trayCalendarWindow?.IsVisible == true)
            trayCalendarWindow.Hide();
        else
            OpenCalendarWidget();
    }

    private void OpenCalendarWidget()
    {
        settingsPopupWindow?.Hide();
        cityPickerWindow?.Hide();
        radioWidgetWindow?.Hide();
        trayCalendarWindow ??= new TrayCalendarWindow(cityService, ShowSettingsPopup, ShowCityPicker, ShowRadioWidget);
        if (trayCalendarWindow.IsVisible)
        {
            trayCalendarWindow.Activate();
            return;
        }
        trayCalendarWindow.ShowWidget();
    }

    private void ShowSettingsPopup()
    {
        trayCalendarWindow?.Hide();
        cityPickerWindow?.Hide();
        radioWidgetWindow?.Hide();
        settingsPopupWindow ??= new SettingsPopupWindow(
            () =>
            {
                trayCalendarWindow?.RefreshTheme();
                radioWidgetWindow?.RefreshTheme();
            },
            OpenCalendarWidget);
        settingsPopupWindow.ShowPopup();
    }

    private void ShowCityPicker()
    {
        trayCalendarWindow?.Hide();
        settingsPopupWindow?.Hide();
        radioWidgetWindow?.Hide();
        cityPickerWindow ??= new CityPickerWindow(cityService);
        cityPickerWindow.ShowPicker(
            DataService.Load().PrayerCityKey,
            city =>
            {
                UserState state = DataService.Load();
                state.PrayerCityKey = city.Key;
                DataService.Save(state);
                trayCalendarWindow?.SetPrayerCity(city);
                OpenCalendarWidget();
            },
            OpenCalendarWidget);
    }

    private RadioPlayerService RadioPlayer => radioPlayerService ??=
        new RadioPlayerService(radioStationService, DataService.Load().RadioVolume);

    private void ShowRadioWidget()
    {
        trayCalendarWindow?.Hide();
        settingsPopupWindow?.Hide();
        cityPickerWindow?.Hide();
        radioWidgetWindow ??= new RadioWidgetWindow(radioStationService, RadioPlayer, OpenCalendarWidget);
        if (radioWidgetWindow.IsVisible)
        {
            radioWidgetWindow.Activate();
            return;
        }
        radioWidgetWindow.ShowWidget();
    }

    private void UpdateTrayDayIcon()
    {
        if (trayIcon == null) return;
        DateTime today = CalendarService.TehranNow.Date;
        UpdateTrayTooltip(today);
        int day = calendar.Day(today);
        if (day == renderedPersianDay && trayIcon.Icon != null) return;

        Icon nextIcon = CreateDayIcon(day);
        Icon? previous = trayDayIcon;
        trayDayIcon = nextIcon;
        trayIcon.Icon = nextIcon;
        renderedPersianDay = day;
        previous?.Dispose();
    }

    private void UpdateTrayTooltip(DateTime today)
    {
        if (trayIcon == null) return;
        int year = calendar.Year(today);
        int month = calendar.Month(today);
        int day = calendar.Day(today);
        bool holiday = calendar.IsHoliday(year, month, day) || today.DayOfWeek == DayOfWeek.Friday;
        string? occasion = calendar.EventsFor(year, month, day).FirstOrDefault();
        string tooltip = $"امروز {calendar.LongPersianDate(today)}";
        if (holiday) tooltip += " • تعطیل";
        else if (!string.IsNullOrWhiteSpace(occasion)) tooltip += $" • {occasion}";
        trayIcon.Text = tooltip.Length <= 63 ? tooltip : tooltip[..60] + "…";
    }

    private static Icon CreateDayIcon(int day)
    {
        using var bitmap = new Bitmap(64, 64, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using var background = new SolidBrush(System.Drawing.Color.FromArgb(79, 70, 229));
            using var path = RoundedRectangle(new RectangleF(2, 2, 60, 60), 15);
            graphics.FillPath(background, path);

            float size = day < 10 ? 44 : 39;
            using var font = new Font("Segoe UI", size, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel);
            using var textBrush = new SolidBrush(System.Drawing.Color.White);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            graphics.DrawString(day.ToString(CultureInfo.InvariantCulture), font, textBrush, new RectangleF(0, -3, 64, 64), format);
        }

        IntPtr handle = bitmap.GetHicon();
        try
        {
            using Icon temporary = Icon.FromHandle(handle);
            return (Icon)temporary.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
    {
        float diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr handle);

    private void ExitApplication()
    {
        trayDateTimer?.Stop();
        trayIcon?.Dispose();
        trayIcon = null;
        trayDayIcon?.Dispose();
        trayDayIcon = null;
        trayCalendarWindow?.ForceClose();
        trayCalendarWindow = null;
        settingsPopupWindow?.ForceClose();
        settingsPopupWindow = null;
        cityPickerWindow?.ForceClose();
        cityPickerWindow = null;
        radioWidgetWindow?.ForceClose();
        radioWidgetWindow = null;
        radioPlayerService?.Dispose();
        radioPlayerService = null;
        Shutdown();
    }

    private static void RenderWindow(Window window, string path)
    {
        var bounds = VisualTreeHelper.GetDescendantBounds(window);
        var bitmap = new RenderTargetBitmap(
            Math.Max(1, (int)Math.Ceiling(bounds.Width)),
            Math.Max(1, (int)Math.Ceiling(bounds.Height)),
            96,
            96,
            PixelFormats.Pbgra32);
        bitmap.Render(window);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }

    private static void WaitForVisualStability(Window window, int milliseconds)
    {
        var frame = new System.Windows.Threading.DispatcherFrame();
        var timer = new System.Windows.Threading.DispatcherTimer(
            System.Windows.Threading.DispatcherPriority.Background,
            window.Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(milliseconds)
        };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        System.Windows.Threading.Dispatcher.PushFrame(frame);
    }

    private static bool WaitForCondition(Func<bool> condition, TimeSpan timeout)
    {
        if (condition()) return true;
        bool completed = false;
        var frame = new System.Windows.Threading.DispatcherFrame();
        var pollTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        var timeoutTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = timeout
        };
        pollTimer.Tick += (_, _) =>
        {
            if (!condition()) return;
            completed = true;
            pollTimer.Stop();
            timeoutTimer.Stop();
            frame.Continue = false;
        };
        timeoutTimer.Tick += (_, _) =>
        {
            pollTimer.Stop();
            timeoutTimer.Stop();
            frame.Continue = false;
        };
        pollTimer.Start();
        timeoutTimer.Start();
        System.Windows.Threading.Dispatcher.PushFrame(frame);
        return completed;
    }

    private static bool WithinMinutes(TimeSpan actual, TimeSpan expected, double toleranceMinutes) =>
        Math.Abs((actual - expected).TotalMinutes) <= toleranceMinutes;

    protected override void OnExit(ExitEventArgs e)
    {
        trayDateTimer?.Stop();
        trayIcon?.Dispose();
        trayDayIcon?.Dispose();
        trayCalendarWindow?.ForceClose();
        settingsPopupWindow?.ForceClose();
        cityPickerWindow?.ForceClose();
        radioWidgetWindow?.ForceClose();
        radioPlayerService?.Dispose();
        showSignalRegistration?.Unregister(null);
        showSignal?.Dispose();
        if (ownsInstanceMutex)
        {
            try { instanceMutex?.ReleaseMutex(); } catch (ApplicationException) { }
        }
        instanceMutex?.Dispose();
        base.OnExit(e);
    }
}
