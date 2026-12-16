using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

namespace GahNama.Modern;

public partial class RadioWidgetWindow : Window
{
    private readonly RadioStationService stationService;
    private readonly RadioPlayerService playerService;
    private readonly Action? navigateBack;
    private readonly System.Windows.Threading.DispatcherTimer equalizerTimer = new() { Interval = TimeSpan.FromMilliseconds(170) };
    private readonly Random animationRandom = new();
    private IReadOnlyList<RadioStation> visibleStations = Array.Empty<RadioStation>();
    private UserState state = DataService.Load();
    private bool updatingSelection;
    private bool keepVisibleForTest;

    internal RadioWidgetWindow(RadioStationService stationService, RadioPlayerService playerService, Action? navigateBack = null)
    {
        InitializeComponent();
        this.stationService = stationService;
        this.playerService = playerService;
        this.navigateBack = navigateBack;
        equalizerTimer.Tick += (_, _) => AnimateEqualizer();
        playerService.Changed += PlayerService_Changed;
        playerService.Failed += PlayerService_Failed;
    }

    public void ShowWidget()
    {
        keepVisibleForTest = false;
        state = DataService.Load();
        RadioStation selected = playerService.CurrentStation ?? stationService.Find(state.RadioStationId);
        PopulateSelector(selected.Category, selected.Id);
        updatingSelection = true;
        VolumeSlider.Value = state.RadioVolume;
        updatingSelection = false;
        playerService.SetVolume(state.RadioVolume);
        UpdatePlayerState();
        equalizerTimer.Start();
        Rect workArea = SystemParameters.WorkArea;
        Left = Math.Max(workArea.Left + 12, workArea.Right - Width - 14);
        Top = Math.Max(workArea.Top + 12, workArea.Bottom - Height - 14);
        Show();
        Activate();
    }

    public void PrepareForRender(string? category = null)
    {
        keepVisibleForTest = true;
        state = DataService.Load();
        string renderCategory = category == RadioStationService.Provincial ? RadioStationService.Provincial : state.RadioCategory;
        int stationId = renderCategory == RadioStationService.Provincial && stationService.Find(state.RadioStationId).Category != RadioStationService.Provincial
            ? stationService.ForCategory(RadioStationService.Provincial).First().Id
            : state.RadioStationId;
        PopulateSelector(renderCategory, stationId);
        updatingSelection = true;
        VolumeSlider.Value = state.RadioVolume;
        updatingSelection = false;
        UpdatePlayerState();
    }

    public void ForceClose()
    {
        equalizerTimer.Stop();
        playerService.Changed -= PlayerService_Changed;
        playerService.Failed -= PlayerService_Failed;
        Close();
    }

    public void RefreshTheme()
    {
        ApplyCategoryButtonState();
        UpdatePlayerState();
    }

    private void PopulateSelector(string category, int preferredStationId)
    {
        category = category == RadioStationService.Provincial ? RadioStationService.Provincial : RadioStationService.National;
        RadioStation preferred = stationService.Find(preferredStationId);
        updatingSelection = true;
        state.RadioCategory = category;

        if (category == RadioStationService.Provincial)
        {
            ProvinceColumn.Width = new GridLength(126);
            ProvinceGapColumn.Width = new GridLength(8);
            ProvinceComboBox.Visibility = Visibility.Visible;
            ProvinceComboBox.ItemsSource = stationService.ProvincialRegions;
            string province = preferred.Category == RadioStationService.Provincial && !string.IsNullOrWhiteSpace(preferred.Province)
                ? preferred.Province
                : stationService.ProvincialRegions.Contains(state.RadioProvince) ? state.RadioProvince : stationService.ProvincialRegions.First();
            ProvinceComboBox.SelectedItem = province;
            state.RadioProvince = province;
            visibleStations = stationService.ForProvince(province);
        }
        else
        {
            ProvinceColumn.Width = new GridLength(0);
            ProvinceGapColumn.Width = new GridLength(0);
            ProvinceComboBox.Visibility = Visibility.Collapsed;
            visibleStations = stationService.ForCategory(RadioStationService.National);
        }

        StationComboBox.ItemsSource = visibleStations;
        int selectedIndex = visibleStations.ToList().FindIndex(station => station.Id == preferredStationId);
        StationComboBox.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        updatingSelection = false;
        ApplyCategoryButtonState();
        UpdateSelectionSummary();
    }

    private void ApplyCategoryButtonState()
    {
        bool national = state.RadioCategory != RadioStationService.Provincial;
        SetCategoryButton(NationalButton, national);
        SetCategoryButton(ProvincialButton, !national);
    }

    private void SetCategoryButton(Button button, bool selected)
    {
        button.Background = (Brush)FindResource(selected ? "BrandBrush" : "InputBrush");
        button.Foreground = selected ? Brushes.White : (Brush)FindResource("InkBrush");
        button.BorderBrush = (Brush)FindResource(selected ? "BrandBrush" : "LineBrush");
    }

    private void SelectCategory(string category)
    {
        if (category == state.RadioCategory) return;
        PopulateSelector(category, preferredStationId: -1);
        SaveRadioState();
    }

    private void National_Click(object sender, RoutedEventArgs e) => SelectCategory(RadioStationService.National);
    private void Provincial_Click(object sender, RoutedEventArgs e) => SelectCategory(RadioStationService.Provincial);

    private void ProvinceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (updatingSelection || ProvinceComboBox.SelectedItem is not string province) return;
        state.RadioProvince = province;
        visibleStations = stationService.ForProvince(province);
        updatingSelection = true;
        StationComboBox.ItemsSource = visibleStations;
        StationComboBox.SelectedIndex = visibleStations.Count > 0 ? 0 : -1;
        updatingSelection = false;
        SaveRadioState();
        if (visibleStations.Count > 0) TuneAt(0);
        UpdateSelectionSummary();
    }

    private void StationCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (updatingSelection || StationComboBox.SelectedIndex < 0) return;
        TuneAt(StationComboBox.SelectedIndex);
    }

    private void TuneAt(int index)
    {
        if (visibleStations.Count == 0) return;
        index = (index % visibleStations.Count + visibleStations.Count) % visibleStations.Count;
        RadioStation station = visibleStations[index];
        updatingSelection = true;
        StationComboBox.SelectedIndex = index;
        updatingSelection = false;
        state.RadioStationId = station.Id;
        state.RadioCategory = station.Category;
        if (!string.IsNullOrWhiteSpace(station.Province)) state.RadioProvince = station.Province;
        SaveRadioState();
        UpdateSelectionSummary();
        _ = playerService.TuneAsync(station);
    }

    private void UpdateSelectionSummary()
    {
        RadioStation? station = StationComboBox.SelectedItem as RadioStation;
        int index = Math.Max(0, StationComboBox.SelectedIndex);
        StationCountText.Text = CalendarService.ToPersianDigits($"{visibleStations.Count} شبکه");
        SelectionHintText.Text = station == null
            ? "شبکه‌ای برای این انتخاب ثبت نشده است"
            : state.RadioCategory == RadioStationService.Provincial
                ? CalendarService.ToPersianDigits($"استان {station.Province} • شبکه {index + 1} از {visibleStations.Count}")
                : CalendarService.ToPersianDigits($"شبکه {index + 1} از {visibleStations.Count} • انتخاب مستقیم یا قبلی/بعدی");
    }

    private void Previous_Click(object sender, RoutedEventArgs e) => TuneAt(StationComboBox.SelectedIndex - 1);
    private void Next_Click(object sender, RoutedEventArgs e) => TuneAt(StationComboBox.SelectedIndex + 1);

    private async void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        RadioStation fallback = StationComboBox.SelectedItem as RadioStation ?? stationService.Find(state.RadioStationId);
        await playerService.ToggleAsync(fallback);
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (VolumeText == null) return;
        int percent = (int)Math.Round(e.NewValue * 100);
        VolumeText.Text = CalendarService.ToPersianDigits($"{percent}%");
        if (updatingSelection) return;
        playerService.SetVolume(e.NewValue);
        state.RadioVolume = e.NewValue;
        SaveRadioState();
    }

    private void SaveRadioState() => DataService.Save(state);
    private void PlayerService_Changed() { if (!Dispatcher.HasShutdownStarted) Dispatcher.BeginInvoke(UpdatePlayerState); }

    private void PlayerService_Failed(string message)
    {
        if (Dispatcher.HasShutdownStarted) return;
        Dispatcher.BeginInvoke(() => { HeroStatusText.Text = message; PlayPauseButton.Content = "▶"; });
    }

    private void UpdatePlayerState()
    {
        RadioStation? station = playerService.CurrentStation ?? StationComboBox.SelectedItem as RadioStation;
        if (station == null) return;
        HeroStationText.Text = station.Name;
        HeroCategoryText.Text = station.Category == RadioStationService.Provincial ? $"استان {station.Province}" : "شبکه سراسری";
        HeroChannelText.Text = station.ChannelLabel;
        HeroStatusText.Text = playerService.IsTuning
            ? "در حال اتصال و آماده‌سازی بافر پایدار…"
            : playerService.IsPlaying ? "در حال پخش زنده" : "آماده پخش";
        PlayPauseButton.Content = playerService.IsPlaying ? "Ⅱ" : "▶";
        AnimateEqualizer();
    }

    private void AnimateEqualizer()
    {
        Border[] bars = { Bar1, Bar2, Bar3, Bar4, Bar5 };
        foreach (Border bar in bars) bar.Height = playerService.IsPlaying ? animationRandom.Next(5, 22) : 5;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        equalizerTimer.Stop();
        Hide();
        navigateBack?.Invoke();
    }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        if (keepVisibleForTest) return;
        equalizerTimer.Stop();
        Hide();
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        Back_Click(sender, e);
        e.Handled = true;
    }
}
