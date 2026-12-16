using System.Windows;
using System.Windows.Input;

namespace GahNama.Modern;

public partial class CityPickerWindow : Window
{
    private readonly IranCityService cityService;
    private Action<IranCity>? citySelected;
    private Action? navigateBack;
    private bool loading;
    private bool keepVisibleForTest;

    internal CityPickerWindow(IranCityService cityService)
    {
        InitializeComponent();
        this.cityService = cityService;
    }

    internal void ShowPicker(string? currentKey, Action<IranCity> onSelected, Action? onBack = null)
    {
        keepVisibleForTest = false;
        citySelected = onSelected;
        navigateBack = onBack;
        LoadSelection(currentKey);

        Rect workArea = SystemParameters.WorkArea;
        Left = Math.Max(workArea.Left + 12, workArea.Right - Width - 14);
        Top = Math.Max(workArea.Top + 12, workArea.Bottom - Height - 14);
        Show();
        Activate();
        ProvinceComboBox.Focus();
    }

    public void PrepareForRender(string? currentKey = null)
    {
        keepVisibleForTest = true;
        LoadSelection(currentKey);
    }

    public void ForceClose() => Close();

    private void LoadSelection(string? currentKey)
    {
        loading = true;
        ProvinceComboBox.ItemsSource = cityService.Provinces;
        IranCity current = cityService.Find(currentKey);
        ProvinceComboBox.SelectedItem = current.Province;
        CityComboBox.ItemsSource = cityService.CitiesForProvince(current.Province);
        CityComboBox.SelectedItem = CityComboBox.Items.Cast<IranCity>()
            .FirstOrDefault(city => city.Key == current.Key);
        loading = false;
        UpdateSelectionState();
    }

    private void Province_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (loading) return;
        string? province = ProvinceComboBox.SelectedItem as string;
        CityComboBox.ItemsSource = cityService.CitiesForProvince(province);
        CityComboBox.SelectedIndex = -1;
        UpdateSelectionState();
        CityComboBox.Focus();
    }

    private void City_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (!loading) UpdateSelectionState();
    }

    private void UpdateSelectionState()
    {
        string? province = ProvinceComboBox.SelectedItem as string;
        int cityCount = string.IsNullOrWhiteSpace(province) ? 0 : cityService.CitiesForProvince(province).Count;
        ChooseButton.IsEnabled = CityComboBox.SelectedItem is IranCity;
        ResultCountText.Text = CityComboBox.SelectedItem is IranCity city
            ? $"{city.Name}، استان {city.Province}"
            : string.IsNullOrWhiteSpace(province)
                ? $"{CalendarService.ToPersianDigits(cityService.Provinces.Count.ToString())} استان در دسترس است"
                : $"{CalendarService.ToPersianDigits(cityCount.ToString())} شهر در استان {province}؛ یک شهر انتخاب کنید";
    }

    private void ChooseSelected()
    {
        if (CityComboBox.SelectedItem is not IranCity city) return;
        Hide();
        citySelected?.Invoke(city);
    }

    private void Choose_Click(object sender, RoutedEventArgs e) => ChooseSelected();

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        navigateBack?.Invoke();
    }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        if (!keepVisibleForTest) Hide();
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Hide();
            navigateBack?.Invoke();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && ChooseButton.IsEnabled)
        {
            ChooseSelected();
            e.Handled = true;
        }
    }
}
