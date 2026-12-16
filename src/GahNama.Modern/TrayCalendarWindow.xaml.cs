using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Orientation = System.Windows.Controls.Orientation;

namespace GahNama.Modern;

public partial class TrayCalendarWindow : Window
{
    private readonly CalendarService calendar = new();
    private readonly HadithService hadithService = new();
    private readonly IranCityService cityService;
    private readonly PrayerTimesService prayerTimesService = new();
    private readonly Action? openSettings;
    private readonly Action? openCityPicker;
    private readonly Action? openRadio;
    private readonly System.Windows.Threading.DispatcherTimer clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private DateTime visibleMonth = CalendarService.TehranNow.Date;
    private DateTime selectedDate = CalendarService.TehranNow.Date;
    private DateTime observedTehranDate = CalendarService.TehranNow.Date;
    private IranCity selectedCity;
    private bool keepVisibleForTest;

    internal TrayCalendarWindow(
        IranCityService? cityService = null,
        Action? openSettings = null,
        Action? openCityPicker = null,
        Action? openRadio = null)
    {
        InitializeComponent();
        this.cityService = cityService ?? new IranCityService();
        this.openSettings = openSettings;
        this.openCityPicker = openCityPicker;
        this.openRadio = openRadio;
        selectedCity = this.cityService.Find(DataService.Load().PrayerCityKey);
        clockTimer.Tick += (_, _) => UpdateClock();
    }

    public void ShowWidget()
    {
        keepVisibleForTest = false;
        DateTime today = CalendarService.TehranNow.Date;
        observedTehranDate = today;
        selectedDate = today;
        visibleMonth = calendar.FromPersian(calendar.Year(today), calendar.Month(today), 1);
        selectedCity = cityService.Find(DataService.Load().PrayerCityKey);
        RefreshAll();
        clockTimer.Start();

        Rect workArea = SystemParameters.WorkArea;
        Left = Math.Max(workArea.Left + 12, workArea.Right - Width - 14);
        Top = Math.Max(workArea.Top + 12, workArea.Bottom - Height - 14);
        Show();
        Activate();
    }

    public void PrepareForRender(DateTime? previewDate = null)
    {
        keepVisibleForTest = true;
        selectedCity = cityService.Find(DataService.Load().PrayerCityKey);
        if (previewDate.HasValue)
        {
            selectedDate = previewDate.Value.Date;
            visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1);
        }
        RefreshAll();
    }

    public void ForceClose()
    {
        clockTimer.Stop();
        Close();
    }

    public void RefreshTheme()
    {
        RenderCalendar();
        UpdateClock();
    }

    internal void SetPrayerCity(IranCity city)
    {
        selectedCity = city;
        UserState state = DataService.Load();
        state.PrayerCityKey = city.Key;
        DataService.Save(state);
        RenderPrayerTimes();
    }

    private void RefreshAll()
    {
        RenderCalendar();
        RenderDailyWisdom();
        UpdateClock();
    }

    private void RenderHeader()
    {
        int year = calendar.Year(selectedDate);
        int month = calendar.Month(selectedDate);
        int day = calendar.Day(selectedDate);
        IReadOnlyList<string> events = calendar.EventsFor(year, month, day);
        bool holiday = calendar.IsHoliday(year, month, day) || selectedDate.DayOfWeek == DayOfWeek.Friday;
        string occasion = events.Count == 0
            ? (holiday ? "تعطیل" : "روز کاری")
            : string.Join(" • ", events);
        HeaderDayNumber.Text = CalendarService.ToPersianDigits(day.ToString());
        HeaderDateText.Text = calendar.LongPersianDate(selectedDate);
        HeaderOccasionText.Text = (holiday ? "تعطیل  •  " : string.Empty) + occasion;
        HeaderEquivalentText.Text = $"میلادی {calendar.GregorianDate(selectedDate)}  •  قمری {calendar.HijriDate(selectedDate)}";
        string fullOccasion = (holiday ? "تعطیل  •  " : string.Empty) + occasion;
        HeaderOccasionText.ToolTip = fullOccasion;
    }

    private void UpdateClock()
    {
        DateTime tehranNow = CalendarService.TehranNow;
        ClockText.Text = CalendarService.ToPersianDigits(tehranNow.ToString("HH:mm:ss"));
        if (tehranNow.Date != observedTehranDate)
        {
            bool wasFollowingToday = selectedDate == observedTehranDate;
            observedTehranDate = tehranNow.Date;
            RenderDailyWisdom();
            if (wasFollowingToday)
            {
                selectedDate = observedTehranDate;
                visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1);
                RenderCalendar();
            }
        }
    }

    private void RenderCalendar()
    {
        int year = calendar.Year(visibleMonth);
        int month = calendar.Month(visibleMonth);
        MonthTitle.Text = CalendarService.ToPersianDigits($"{CalendarService.MonthName(month)} {year}");
        CalendarDays.Children.Clear();

        DateTime first = calendar.FromPersian(year, month, 1);
        DateTime today = CalendarService.TehranNow.Date;
        int start = ((int)first.DayOfWeek + 1) % 7;
        for (int cell = 0; cell < 42; cell++)
        {
            DateTime date = first.AddDays(cell - start);
            int cellYear = calendar.Year(date);
            int cellMonth = calendar.Month(date);
            int cellDay = calendar.Day(date);
            bool inMonth = cellYear == year && cellMonth == month;
            bool isToday = date == today;
            bool isSelected = date == selectedDate;
            bool holiday = calendar.IsHoliday(cellYear, cellMonth, cellDay) || date.DayOfWeek == DayOfWeek.Friday;
            IReadOnlyList<string> events = calendar.EventsFor(cellYear, cellMonth, cellDay);

            var content = new Grid();
            content.RowDefinitions.Add(new RowDefinition());
            content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var number = new TextBlock
            {
                Text = CalendarService.ToPersianDigits(cellDay.ToString()),
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = isToday || isSelected ? FontWeights.SemiBold : FontWeights.Normal
            };
            content.Children.Add(number);

            if (events.Count > 0 || holiday)
            {
                var markers = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
                if (events.Count > 0) markers.Children.Add(Dot(Brush("BrandBrush", Brushes.SlateBlue)));
                if (holiday) markers.Children.Add(Dot(Brush("DangerBrush", Brushes.IndianRed)));
                Grid.SetRow(markers, 1);
                content.Children.Add(markers);
            }

            var button = new Button
            {
                Style = (Style)FindResource("WidgetDayStyle"),
                Content = content,
                Tag = date,
                Opacity = inMonth ? 1 : 0.30,
                ToolTip = BuildDayToolTip(date, events, holiday)
            };
            if (holiday) button.Foreground = Brush("DangerBrush", Brushes.IndianRed);
            if (holiday && !isSelected)
                button.Background = Brush("HolidaySoftBrush", Brushes.MistyRose);
            if (isToday)
            {
                button.BorderBrush = Brush("BrandBrush", Brushes.SlateBlue);
                button.BorderThickness = new Thickness(2);
            }
            if (isSelected)
            {
                button.Background = Brush("BrandBrush", Brushes.SlateBlue);
                button.Foreground = Brushes.White;
                number.Foreground = Brushes.White;
            }
            button.Click += Day_Click;
            CalendarDays.Children.Add(button);
        }
        RenderHeader();
        RenderPrayerTimes();
    }

    private void RenderPrayerTimes()
    {
        PrayerTimes times = prayerTimesService.Calculate(selectedDate, selectedCity);
        PrayerCityText.Text = $"افق {selectedCity.Name}";
        PrayerCityButton.ToolTip =
            $"{selectedCity.Name}، استان {selectedCity.Province}\n" +
            $"اوقات شرعی {calendar.LongPersianDate(selectedDate)}\n" +
            $"روش محاسبه: {PrayerTimesService.MethodName}\n" +
            $"{PrayerTimesService.CalculationNote}\n" +
            CalendarService.ToPersianDigits($"مختصات: {selectedCity.Latitude:0.####}، {selectedCity.Longitude:0.####}");
        FajrTimeText.Text = PrayerTimesService.Format(times.Fajr);
        SunriseTimeText.Text = PrayerTimesService.Format(times.Sunrise);
        DhuhrTimeText.Text = PrayerTimesService.Format(times.Dhuhr);
        SunsetTimeText.Text = PrayerTimesService.Format(times.Sunset);
        MaghribTimeText.Text = PrayerTimesService.Format(times.Maghrib);
    }

    private static Border Dot(Brush brush) => new()
    {
        Width = 4,
        Height = 4,
        CornerRadius = new CornerRadius(2),
        Background = brush,
        Margin = new Thickness(2, 0, 2, 1)
    };

    private string BuildDayToolTip(DateTime date, IReadOnlyList<string> events, bool holiday)
    {
        string details = events.Count > 0
            ? string.Join("\n", events)
            : holiday ? "تعطیل" : "بدون مناسبت ثبت‌شده";
        return calendar.LongPersianDate(date) + "\n" + details;
    }

    private void Day_Click(object sender, RoutedEventArgs e)
    {
        selectedDate = (DateTime)((Button)sender).Tag;
        if (calendar.Year(selectedDate) != calendar.Year(visibleMonth) || calendar.Month(selectedDate) != calendar.Month(visibleMonth))
            visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1);
        RenderCalendar();
    }

    private void PreviousMonth_Click(object sender, RoutedEventArgs e)
    {
        visibleMonth = calendar.ShiftPersianMonth(visibleMonth, -1);
        selectedDate = calendar.FromPersian(calendar.Year(visibleMonth), calendar.Month(visibleMonth), 1);
        RenderCalendar();
    }

    private void NextMonth_Click(object sender, RoutedEventArgs e)
    {
        visibleMonth = calendar.ShiftPersianMonth(visibleMonth, 1);
        selectedDate = calendar.FromPersian(calendar.Year(visibleMonth), calendar.Month(visibleMonth), 1);
        RenderCalendar();
    }
    private void Today_Click(object sender, RoutedEventArgs e)
    {
        selectedDate = CalendarService.TehranNow.Date;
        visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1);
        RenderCalendar();
    }

    private void RenderDailyWisdom()
    {
        DailyWisdom wisdom = hadithService.ForDate(CalendarService.TehranNow.Date);
        HadithText.Text = "«" + wisdom.Text + "»";
        HadithMeaningText.Text = "معنی: " + wisdom.Meaning;
        HadithSourceText.Text = wisdom.Source;
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        clockTimer.Stop();
        Hide();
        openSettings?.Invoke();
    }

    private void PrayerCity_Click(object sender, RoutedEventArgs e)
    {
        clockTimer.Stop();
        Hide();
        openCityPicker?.Invoke();
    }

    private void Radio_Click(object sender, RoutedEventArgs e)
    {
        clockTimer.Stop();
        Hide();
        openRadio?.Invoke();
    }

    private void Close_Click(object sender, RoutedEventArgs e) { clockTimer.Stop(); Hide(); }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        if (!keepVisibleForTest) { clockTimer.Stop(); Hide(); }
    }

    private Brush Brush(string key, Brush fallback) => TryFindResource(key) as Brush ?? fallback;
}
