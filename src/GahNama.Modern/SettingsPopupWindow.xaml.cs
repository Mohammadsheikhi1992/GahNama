using Microsoft.Win32;
using System.Diagnostics;
using System.Reflection;
using System.Windows;

namespace GahNama.Modern;

public partial class SettingsPopupWindow : Window
{
    private readonly Action? themeChanged;
    private readonly Action? navigateBack;
    private UserState state = DataService.Load();
    private bool loading;
    private bool keepVisibleForTest;
    private bool showingProductInfo;

    public SettingsPopupWindow(Action? themeChanged = null, Action? navigateBack = null)
    {
        InitializeComponent();
        this.themeChanged = themeChanged;
        this.navigateBack = navigateBack;
        Version? version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = $"گاه‌نما {CalendarService.ToPersianDigits(
            $"{version?.Major ?? 3}.{version?.Minor ?? 9}.{Math.Max(0, version?.Build ?? 0)}")}";
    }

    public void ShowPopup()
    {
        keepVisibleForTest = false;
        state = DataService.Load();
        loading = true;
        StartupCheckBox.IsChecked = IsStartupEnabled();
        loading = false;
        UpdateThemeButtons();
        Rect workArea = SystemParameters.WorkArea;
        Left = Math.Max(workArea.Left + 12, workArea.Right - Width - 14);
        Top = Math.Max(workArea.Top + 12, workArea.Bottom - Height - 14);
        Show();
        Activate();
    }

    public void PrepareForRender(string? previewTheme = null)
    {
        keepVisibleForTest = true;
        if (!string.IsNullOrWhiteSpace(previewTheme)) state.Theme = previewTheme;
        loading = true;
        StartupCheckBox.IsChecked = IsStartupEnabled();
        loading = false;
        UpdateThemeButtons();
    }

    public void ForceClose() => Close();

    private void SetTheme(string theme)
    {
        ThemeService.Apply(theme);
        state.Theme = theme;
        DataService.Save(state);
        UpdateThemeButtons();
        SettingsStatusText.Text = "ظاهر ویجت ذخیره شد.";
        themeChanged?.Invoke();
    }

    private void UpdateThemeButtons()
    {
        if (LightThemeButton == null || DarkThemeButton == null) return;
        bool dark = string.Equals(state.Theme, ThemeService.Dark, StringComparison.OrdinalIgnoreCase);
        ApplyThemeButtonState(LightThemeButton, selected: !dark);
        ApplyThemeButtonState(DarkThemeButton, selected: dark);
    }

    private void ApplyThemeButtonState(System.Windows.Controls.Button button, bool selected)
    {
        button.Background = (System.Windows.Media.Brush)FindResource(selected ? "BrandBrush" : "InputBrush");
        button.Foreground = selected
            ? System.Windows.Media.Brushes.White
            : (System.Windows.Media.Brush)FindResource("InkBrush");
        button.BorderBrush = (System.Windows.Media.Brush)FindResource(selected ? "BrandBrush" : "LineBrush");
    }

    private void LightTheme_Click(object sender, RoutedEventArgs e) => SetTheme(ThemeService.Light);
    private void DarkTheme_Click(object sender, RoutedEventArgs e) => SetTheme(ThemeService.Dark);

    private void Startup_Changed(object sender, RoutedEventArgs e)
    {
        if (loading) return;
        using RegistryKey? key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
        if (key == null) return;
        if (StartupCheckBox.IsChecked == true)
            key.SetValue("GahNama", $"\"{Environment.ProcessPath}\" --background");
        else
            key.DeleteValue("GahNama", false);
        SettingsStatusText.Text = StartupCheckBox.IsChecked == true
            ? "اجرای خودکار فعال شد."
            : "اجرای خودکار غیرفعال شد.";
    }

    private static bool IsStartupEnabled()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
        string? value = key?.GetValue("GahNama") as string;
        return !string.IsNullOrWhiteSpace(value) &&
               value.Contains(Environment.ProcessPath ?? "GahNama.exe", StringComparison.OrdinalIgnoreCase);
    }

    private void Website_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("https://quqnoos.ir") { UseShellExecute = true }); }
        catch { SettingsStatusText.Text = "باز کردن وب‌سایت ممکن نشد."; }
    }

    private void Phone_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Clipboard.SetText("09359006837");
        SettingsStatusText.Text = "شماره تماس کپی شد.";
    }

    private void ProductInfo_Click(object sender, RoutedEventArgs e) => OpenProductInfo(ProductInfoSection.Product);
    private void InstallGuide_Click(object sender, RoutedEventArgs e) => OpenProductInfo(ProductInfoSection.Install);
    private void Privacy_Click(object sender, RoutedEventArgs e) => OpenProductInfo(ProductInfoSection.Privacy);
    private void Terms_Click(object sender, RoutedEventArgs e) => OpenProductInfo(ProductInfoSection.Terms);

    private void OpenProductInfo(ProductInfoSection section)
    {
        try
        {
            showingProductInfo = true;
            var window = new ProductInfoWindow(section) { Owner = this };
            window.ShowDialog();
            SettingsStatusText.Text = "مرکز اطلاعات گاه‌نما باز شد.";
        }
        catch
        {
            SettingsStatusText.Text = "باز کردن مرکز اطلاعات ممکن نشد.";
        }
        finally { showingProductInfo = false; }
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        navigateBack?.Invoke();
    }
    private void Window_Deactivated(object sender, EventArgs e) { if (!keepVisibleForTest && !showingProductInfo) Hide(); }
}
