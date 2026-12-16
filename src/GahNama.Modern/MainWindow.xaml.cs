using Microsoft.Win32;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using TextBlock = System.Windows.Controls.TextBlock;

namespace GahNama.Modern;

public partial class MainWindow : FluentWindow
{
    private readonly CalendarService calendar = new();
    private readonly UserState state = DataService.Load();
    private readonly System.Windows.Threading.DispatcherTimer clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly System.Windows.Threading.DispatcherTimer noteTimer = new() { Interval = TimeSpan.FromMilliseconds(700) };
    private DateTime visibleMonth = DateTime.Today;
    private DateTime selectedDate = DateTime.Today;
    private bool allowClose;
    private bool loadingNote;
    private bool loadingStartup;

    public MainWindow()
    {
        InitializeComponent();
        ApplyTheme(state.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
            ? ApplicationTheme.Dark
            : ApplicationTheme.Light);

        clockTimer.Tick += (_, _) => UpdateClock();
        noteTimer.Tick += (_, _) => SaveNoteNow();
        clockTimer.Start();

        Loaded += (_, _) => LoadAllContent();
    }

    public void LoadForTest()
    {
        LoadAllContent();
    }

    public void ForceClose()
    {
        allowClose = true;
        SaveNoteNow();
        DataService.Save(state);
        Close();
    }

    public void ShowCalendarPage() => NavigateTo("Calendar");

    public void ShowDashboardPage() => NavigateTo("Dashboard");

    public void UpdateQuickNoteFromWidget(string note)
    {
        state.QuickNote = note;
        loadingNote = true;
        QuickNoteTextBox.Text = note;
        loadingNote = false;
        DataService.Save(state);
    }

    public void ShowPageForTest(string page) => NavigateTo(page);

    public void SetThemeForTest(string theme) => ApplyTheme(
        theme.Equals("Dark", StringComparison.OrdinalIgnoreCase) ? ApplicationTheme.Dark : ApplicationTheme.Light);

    private void LoadAllContent()
    {
        DateTime now = DateTime.Now;
        visibleMonth = calendar.FromPersian(calendar.Year(now), calendar.Month(now), 1);
        selectedDate = now.Date;

        loadingNote = true;
        QuickNoteTextBox.Text = state.QuickNote;
        loadingNote = false;

        ConvertYearText.Text = calendar.Year(now).ToString(CultureInfo.InvariantCulture);
        ConvertMonthText.Text = calendar.Month(now).ToString(CultureInfo.InvariantCulture);
        ConvertDayText.Text = calendar.Day(now).ToString(CultureInfo.InvariantCulture);

        loadingStartup = true;
        StartupCheckBox.IsChecked = IsStartupEnabled();
        loadingStartup = false;

        RefreshDashboard();
        RenderCalendar();
        RenderTasks();
        UpdateClock();
    }

    private void RefreshDashboard()
    {
        DateTime now = DateTime.Now;
        string longDate = calendar.LongPersianDate(now);
        DashboardDateText.Text = longDate;
        HeroDateText.Text = longDate;

        var hijri = new HijriCalendar();
        string gregorian = now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        string hijriDate = $"{hijri.GetYear(now):0000}/{hijri.GetMonth(now):00}/{hijri.GetDayOfMonth(now):00}";
        HeroSecondaryText.Text = CalendarService.ToPersianDigits($"میلادی {gregorian}  •  قمری {hijriDate}");

        var todayEvents = calendar.EventsFor(calendar.Year(now), calendar.Month(now), calendar.Day(now));
        HeroEventText.Text = todayEvents.Count == 0 ? "امروز مناسبت رسمی ثبت نشده است" : string.Join(" • ", todayEvents);

        int dayOfYear = calendar.DayOfYear(now);
        int daysInYear = calendar.Persian.GetDaysInYear(calendar.Year(now));
        int progress = (int)Math.Round(dayOfYear * 100d / daysInYear);
        DayOfYearText.Text = CalendarService.ToPersianDigits($"{dayOfYear} از {daysInYear}");
        YearProgressText.Text = CalendarService.ToPersianDigits($"{progress}٪");
        int openTasks = state.Tasks.Count(x => !x.IsDone);
        OpenTasksText.Text = CalendarService.ToPersianDigits(openTasks.ToString());

        List<CalendarEventInfo> upcoming = calendar.Upcoming(now.Date.AddDays(1), 5);
        NextEventDaysText.Text = upcoming.Count == 0
            ? "—"
            : CalendarService.ToPersianDigits(upcoming[0].DaysAway <= 1 ? "فردا" : $"{upcoming[0].DaysAway + 1} روز");

        UpcomingEventsPanel.Children.Clear();
        if (upcoming.Count == 0)
        {
            UpcomingEventsPanel.Children.Add(EmptyState("رویداد آینده‌ای در داده‌های فعلی وجود ندارد."));
        }
        else
        {
            foreach (CalendarEventInfo item in upcoming)
                UpcomingEventsPanel.Children.Add(BuildUpcomingEventRow(item));
        }

        RenderDashboardTasks();
    }

    private void UpdateClock()
    {
        LiveClockText.Text = CalendarService.ToPersianDigits(DateTime.Now.ToString("HH:mm:ss"));
        if (DateTime.Now.Second == 0) DashboardDateText.Text = calendar.LongPersianDate(DateTime.Now);
    }

    private UIElement BuildUpcomingEventRow(CalendarEventInfo item)
    {
        var border = new Border
        {
            Background = Brush("CardBrush", Brushes.White),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(12),
            Margin = new Thickness(0, 0, 0, 8)
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var dateBadge = new Border
        {
            Width = 42,
            Height = 42,
            CornerRadius = new CornerRadius(12),
            Background = item.IsHoliday ? Brush("DangerBrush", Brushes.IndianRed) : Brush("SoftBrandBrush", Brushes.Lavender)
        };
        dateBadge.Child = new TextBlock
        {
            Text = CalendarService.ToPersianDigits(calendar.Day(item.Date).ToString()),
            FontSize = 17,
            FontWeight = FontWeights.SemiBold,
            Foreground = item.IsHoliday ? Brushes.White : Brush("BrandBrush", Brushes.SlateBlue),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        grid.Children.Add(dateBadge);

        var text = new StackPanel { Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock { Text = item.Title, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
        text.Children.Add(new TextBlock { Text = item.PersianDate, Foreground = Brush("MutedBrush", Brushes.Gray), FontSize = 11, Margin = new Thickness(0, 3, 0, 0) });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var away = new TextBlock
        {
            Text = CalendarService.ToPersianDigits(item.DaysAway <= 1 ? "فردا" : $"{item.DaysAway + 1} روز دیگر"),
            Foreground = Brush("BrandBrush", Brushes.SlateBlue),
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 12
        };
        Grid.SetColumn(away, 2);
        grid.Children.Add(away);
        border.Child = grid;
        return border;
    }

    private void RenderCalendar()
    {
        int year = calendar.Year(visibleMonth);
        int month = calendar.Month(visibleMonth);
        CalendarMonthTitle.Text = CalendarService.ToPersianDigits($"{CalendarService.MonthName(month)} {year}");
        CalendarDays.Children.Clear();

        DateTime first = calendar.FromPersian(year, month, 1);
        int start = ((int)first.DayOfWeek + 1) % 7;

        for (int cell = 0; cell < 42; cell++)
        {
            DateTime date = first.AddDays(cell - start);
            int cellYear = calendar.Year(date);
            int cellMonth = calendar.Month(date);
            int cellDay = calendar.Day(date);
            bool inMonth = cellYear == year && cellMonth == month;
            bool isToday = date.Date == DateTime.Today;
            bool isSelected = date.Date == selectedDate.Date;
            bool isHoliday = calendar.IsHoliday(cellYear, cellMonth, cellDay) || date.DayOfWeek == DayOfWeek.Friday;
            bool hasEvent = calendar.EventsFor(cellYear, cellMonth, cellDay).Count > 0;

            var content = new Grid();
            content.RowDefinitions.Add(new RowDefinition());
            content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var dayText = new TextBlock
            {
                Text = CalendarService.ToPersianDigits(cellDay.ToString()),
                FontSize = 17,
                FontWeight = isToday || isSelected ? FontWeights.SemiBold : FontWeights.Normal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top
            };
            content.Children.Add(dayText);
            if (hasEvent)
            {
                var dot = new Border
                {
                    Width = 6,
                    Height = 6,
                    CornerRadius = new CornerRadius(3),
                    Background = isHoliday ? Brush("DangerBrush", Brushes.IndianRed) : Brush("BrandBrush", Brushes.SlateBlue),
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 5, 1, 0)
                };
                Grid.SetRow(dot, 1);
                content.Children.Add(dot);
            }

            var button = new Button
            {
                Style = (Style)FindResource("CalendarDayStyle"),
                Content = content,
                Tag = date,
                Opacity = inMonth ? 1 : 0.38
            };
            if (isHoliday) button.Foreground = Brush("DangerBrush", Brushes.IndianRed);
            if (isToday)
            {
                button.BorderBrush = Brush("BrandBrush", Brushes.SlateBlue);
                button.BorderThickness = new Thickness(2);
            }
            if (isSelected)
            {
                button.Background = Brush("BrandBrush", Brushes.SlateBlue);
                button.Foreground = Brushes.White;
                dayText.Foreground = Brushes.White;
                button.BorderBrush = Brush("BrandBrush", Brushes.SlateBlue);
            }
            button.Click += CalendarDay_Click;
            CalendarDays.Children.Add(button);
        }

        UpdateSelectedDateDetails();
    }

    private void CalendarDay_Click(object sender, RoutedEventArgs e)
    {
        selectedDate = (DateTime)((Button)sender).Tag;
        if (calendar.Month(selectedDate) != calendar.Month(visibleMonth) || calendar.Year(selectedDate) != calendar.Year(visibleMonth))
            visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1);
        RenderCalendar();
    }

    private void UpdateSelectedDateDetails()
    {
        int year = calendar.Year(selectedDate);
        int month = calendar.Month(selectedDate);
        int day = calendar.Day(selectedDate);
        SelectedDayNumber.Text = CalendarService.ToPersianDigits(day.ToString());
        SelectedDateTitle.Text = calendar.LongPersianDate(selectedDate);

        var hijri = new HijriCalendar();
        SelectedDateSecondary.Text = CalendarService.ToPersianDigits(
            $"میلادی {selectedDate:yyyy/MM/dd}\nقمری {hijri.GetYear(selectedDate):0000}/{hijri.GetMonth(selectedDate):00}/{hijri.GetDayOfMonth(selectedDate):00}");

        SelectedEventsPanel.Children.Clear();
        var items = calendar.EventsFor(year, month, day);
        if (items.Count == 0)
        {
            SelectedEventsPanel.Children.Add(EmptyState("برای این روز مناسبتی ثبت نشده است."));
        }
        else
        {
            foreach (string title in items)
            {
                var row = new TextBlock { Text = "•  " + title, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 9) };
                if (calendar.IsHoliday(year, month, day)) row.Foreground = Brush("DangerBrush", Brushes.IndianRed);
                SelectedEventsPanel.Children.Add(row);
            }
        }
    }

    private void RenderTasks()
    {
        TasksListPanel.Children.Clear();
        foreach (UserTaskItem task in state.Tasks.OrderBy(x => x.IsDone).ThenByDescending(x => x.CreatedAt))
            TasksListPanel.Children.Add(BuildTaskRow(task, false));
        if (state.Tasks.Count == 0) TasksListPanel.Children.Add(EmptyState("هنوز کاری ثبت نشده؛ اولین کار را اضافه کنید."));
        RenderDashboardTasks();
        OpenTasksText.Text = CalendarService.ToPersianDigits(state.Tasks.Count(x => !x.IsDone).ToString());
    }

    private void RenderDashboardTasks()
    {
        DashboardTasksPanel.Children.Clear();
        var items = state.Tasks.OrderBy(x => x.IsDone).ThenByDescending(x => x.CreatedAt).Take(4).ToList();
        foreach (UserTaskItem task in items) DashboardTasksPanel.Children.Add(BuildTaskRow(task, true));
        if (items.Count == 0) DashboardTasksPanel.Children.Add(EmptyState("فهرست کارها خالی است."));
    }

    private UIElement BuildTaskRow(UserTaskItem task, bool compact)
    {
        var border = new Border
        {
            Background = task.IsDone ? Brush("PageBrush", Brushes.WhiteSmoke) : Brush("CardBrush", Brushes.White),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(12, compact ? 8 : 12, 12, compact ? 8 : 12),
            Margin = new Thickness(0, 0, 0, 8)
        };
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var check = new CheckBox { IsChecked = task.IsDone, VerticalAlignment = VerticalAlignment.Center, Tag = task, Margin = new Thickness(0, 0, 10, 0) };
        check.Checked += TaskCheck_Changed;
        check.Unchecked += TaskCheck_Changed;
        grid.Children.Add(check);

        var title = new TextBlock
        {
            Text = task.Title,
            TextWrapping = compact ? TextWrapping.NoWrap : TextWrapping.Wrap,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = task.IsDone ? Brush("MutedBrush", Brushes.Gray) : Brush("InkBrush", Brushes.Black),
            TextDecorations = task.IsDone ? TextDecorations.Strikethrough : null
        };
        Grid.SetColumn(title, 1);
        grid.Children.Add(title);

        if (!compact)
        {
            var remove = new Button
            {
                Content = "حذف",
                Tag = task,
                Style = (Style)FindResource("PillButtonStyle"),
                Foreground = Brush("DangerBrush", Brushes.IndianRed),
                Margin = new Thickness(10, 0, 0, 0)
            };
            remove.Click += DeleteTask_Click;
            Grid.SetColumn(remove, 2);
            grid.Children.Add(remove);
        }
        border.Child = grid;
        return border;
    }

    private static TextBlock EmptyState(string text) => new()
    {
        Text = text,
        Foreground = new SolidColorBrush(Color.FromRgb(102, 112, 133)),
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(4, 12, 4, 12)
    };

    private void AddTask_Click(object sender, RoutedEventArgs e)
    {
        string title = NewTaskTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(title)) return;
        state.Tasks.Add(new UserTaskItem { Title = title });
        NewTaskTextBox.Clear();
        DataService.Save(state);
        RenderTasks();
    }

    private void TaskCheck_Changed(object sender, RoutedEventArgs e)
    {
        if (((CheckBox)sender).Tag is not UserTaskItem task) return;
        task.IsDone = ((CheckBox)sender).IsChecked == true;
        DataService.Save(state);
        Dispatcher.BeginInvoke(RenderTasks);
    }

    private void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is not UserTaskItem task) return;
        state.Tasks.Remove(task);
        DataService.Save(state);
        RenderTasks();
    }

    private void QuickNote_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (loadingNote) return;
        NoteStatusText.Text = "در حال ذخیره…";
        NoteStatusText.Foreground = Brush("MutedBrush", Brushes.Gray);
        noteTimer.Stop();
        noteTimer.Start();
    }

    private void SaveNoteNow()
    {
        noteTimer.Stop();
        if (QuickNoteTextBox == null) return;
        state.QuickNote = QuickNoteTextBox.Text;
        DataService.Save(state);
        NoteStatusText.Text = "ذخیره‌شده";
        NoteStatusText.Foreground = Brush("SuccessBrush", Brushes.SeaGreen);
    }

    private void ConvertDate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int year = int.Parse(ToLatinDigits(ConvertYearText.Text), CultureInfo.InvariantCulture);
            int month = int.Parse(ToLatinDigits(ConvertMonthText.Text), CultureInfo.InvariantCulture);
            int day = int.Parse(ToLatinDigits(ConvertDayText.Text), CultureInfo.InvariantCulture);
            DateTime date = calendar.FromPersian(year, month, day);
            var hijri = new HijriCalendar();
            GregorianResultText.Text = CalendarService.ToPersianDigits($"{CalendarService.DayName(date)}، {date:yyyy/MM/dd}");
            HijriResultText.Text = CalendarService.ToPersianDigits($"قمری: {hijri.GetYear(date):0000}/{hijri.GetMonth(date):00}/{hijri.GetDayOfMonth(date):00}");
            ConverterResultCard.Background = new SolidColorBrush(Color.FromRgb(245, 243, 255));
            ConverterResultCard.Visibility = Visibility.Visible;
        }
        catch
        {
            GregorianResultText.Text = "تاریخ واردشده معتبر نیست";
            HijriResultText.Text = "روز و ماه را دوباره بررسی کنید.";
            ConverterResultCard.Background = new SolidColorBrush(Color.FromRgb(255, 241, 242));
            ConverterResultCard.Visibility = Visibility.Visible;
        }
    }

    private static string ToLatinDigits(string value)
    {
        const string latin = "0123456789";
        const string persian = "۰۱۲۳۴۵۶۷۸۹";
        for (int i = 0; i < latin.Length; i++) value = value.Replace(persian[i], latin[i]);
        return value;
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.CommandParameter is string page) NavigateTo(page);
    }

    private void NavigateTo(string page)
    {
        DashboardPage.Visibility = page == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
        CalendarPage.Visibility = page == "Calendar" ? Visibility.Visible : Visibility.Collapsed;
        TasksPage.Visibility = page == "Tasks" ? Visibility.Visible : Visibility.Collapsed;
        NotesPage.Visibility = page == "Notes" ? Visibility.Visible : Visibility.Collapsed;
        ConverterPage.Visibility = page == "Converter" ? Visibility.Visible : Visibility.Collapsed;
        SettingsPage.Visibility = page == "Settings" ? Visibility.Visible : Visibility.Collapsed;

        foreach (Button nav in NavigationPanel.Children.OfType<Button>()) nav.Tag = null;
        Button? selected = page switch
        {
            "Dashboard" => DashboardNav,
            "Calendar" => CalendarNav,
            "Tasks" => TasksNav,
            "Notes" => NotesNav,
            "Converter" => ConverterNav,
            "Settings" => SettingsNav,
            _ => DashboardNav
        };
        selected.Tag = "Selected";

        if (page == "Dashboard") RefreshDashboard();
        if (page == "Calendar") RenderCalendar();
        if (page == "Tasks") RenderTasks();
    }

    private void OpenCalendar_Click(object sender, RoutedEventArgs e) => NavigateTo("Calendar");
    private void OpenTasks_Click(object sender, RoutedEventArgs e) => NavigateTo("Tasks");
    private void Today_Click(object sender, RoutedEventArgs e) { selectedDate = DateTime.Today; visibleMonth = calendar.FromPersian(calendar.Year(selectedDate), calendar.Month(selectedDate), 1); RenderCalendar(); }
    private void PreviousMonth_Click(object sender, RoutedEventArgs e) { visibleMonth = visibleMonth.AddMonths(-1); RenderCalendar(); }
    private void NextMonth_Click(object sender, RoutedEventArgs e) { visibleMonth = visibleMonth.AddMonths(1); RenderCalendar(); }

    private void CopySelectedDate_Click(object sender, RoutedEventArgs e) =>
        System.Windows.Clipboard.SetText(calendar.LongPersianDate(selectedDate));

    private void LightTheme_Click(object sender, RoutedEventArgs e) => SetTheme(ApplicationTheme.Light);

    private void DarkTheme_Click(object sender, RoutedEventArgs e) => SetTheme(ApplicationTheme.Dark);

    private void SetTheme(ApplicationTheme theme)
    {
        ApplyTheme(theme);
        state.Theme = theme == ApplicationTheme.Dark ? "Dark" : "Light";
        DataService.Save(state);
        if (IsLoaded)
        {
            RefreshDashboard();
            RenderCalendar();
            RenderTasks();
        }
    }

    private static void ApplyTheme(ApplicationTheme theme)
    {
        // An explicit backdrop avoids the stale Mica surface that Windows can keep
        // when switching from dark back to light while the window is open.
        ApplicationThemeManager.Apply(theme, WindowBackdropType.None, updateAccent: false);
        ApplicationAccentColorManager.Apply(Color.FromRgb(79, 70, 229), theme);

        bool dark = theme == ApplicationTheme.Dark;
        SetBrush("PageBrush", dark ? "#0B1120" : "#F5F7FB");
        SetBrush("InkBrush", dark ? "#F8FAFC" : "#172033");
        SetBrush("MutedBrush", dark ? "#A8B3C7" : "#667085");
        SetBrush("LineBrush", dark ? "#2A3548" : "#E7EAF0");
        SetBrush("CardBrush", dark ? "#131C2E" : "#FFFFFF");
        SetBrush("SoftBrandBrush", dark ? "#28265C" : "#EEEDFF");
        SetBrush("BrandDarkBrush", dark ? "#C7D2FE" : "#3730A3");
    }

    private static void SetBrush(string key, string color)
    {
        System.Windows.Application.Current.Resources[key] =
            new SolidColorBrush((Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
    }

    private void Website_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("https://quqnoos.ir") { UseShellExecute = true });

    private void Phone_Click(object sender, RoutedEventArgs e) =>
        System.Windows.Clipboard.SetText("09359006837");

    private void Startup_Changed(object sender, RoutedEventArgs e)
    {
        if (loadingStartup) return;
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
        if (StartupCheckBox.IsChecked == true)
            key.SetValue("GahNama", $"\"{Environment.ProcessPath}\" --background");
        else
            key.DeleteValue("GahNama", false);
    }

    private static bool IsStartupEnabled()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
        return key?.GetValue("GahNama") != null;
    }

    private System.Windows.Media.Brush Brush(string key, System.Windows.Media.Brush fallback) =>
        TryFindResource(key) as System.Windows.Media.Brush ?? fallback;

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (allowClose) return;
        e.Cancel = true;
        Hide();
    }
}
