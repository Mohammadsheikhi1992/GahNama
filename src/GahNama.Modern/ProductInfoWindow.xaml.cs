using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

namespace GahNama.Modern;

internal enum ProductInfoSection { Product, Install, Privacy, Terms, Security }

public partial class ProductInfoWindow : Window
{
    private static readonly Dictionary<string, (ProductInfoSection Section, string Title, string File)> Topics = new(StringComparer.OrdinalIgnoreCase)
    {
        ["product"] = (ProductInfoSection.Product, "معرفی محصول", "PRODUCT-FA.md"),
        ["install"] = (ProductInfoSection.Install, "راهنمای نصب", "INSTALL-FA.md"),
        ["privacy"] = (ProductInfoSection.Privacy, "حریم خصوصی", "PRIVACY-FA.md"),
        ["terms"] = (ProductInfoSection.Terms, "شرایط استفاده", "TERMS-FA.md"),
        ["security"] = (ProductInfoSection.Security, "امنیت و گزارش", "SECURITY-FA.md")
    };

    private static readonly Regex LinkPattern = new(@"\[([^\]]+)\]\((https?://[^\)]+)\)", RegexOptions.Compiled);
    private static readonly Regex NumberedPattern = new(@"^\d+[\.\)]\s+", RegexOptions.Compiled);
    private ProductInfoSection currentSection;

    internal ProductInfoWindow(ProductInfoSection initialSection = ProductInfoSection.Product)
    {
        InitializeComponent();
        ShowSection(initialSection);
    }

    internal void PrepareForRender(ProductInfoSection section) => ShowSection(section);

    private void Navigation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string key } && Topics.TryGetValue(key, out var topic))
            ShowSection(topic.Section);
    }

    private void ShowSection(ProductInfoSection section)
    {
        currentSection = section;
        var topic = Topics.Values.First(item => item.Section == section);
        HeaderTitleText.Text = topic.Title;
        UpdateNavigationButtons();
        RenderMarkdown(topic.File);
    }

    private void UpdateNavigationButtons()
    {
        foreach (Button button in NavigationPanel.Children.OfType<Button>())
        {
            bool selected = button.Tag is string key && Topics.TryGetValue(key, out var topic) && topic.Section == currentSection;
            button.Background = (Brush)FindResource(selected ? "BrandBrush" : "CardBrush");
            button.Foreground = selected ? Brushes.White : (Brush)FindResource("InkBrush");
            button.BorderBrush = (Brush)FindResource(selected ? "BrandBrush" : "LineBrush");
        }
    }

    private void RenderMarkdown(string fileName)
    {
        DocumentPanel.Children.Clear();
        string path = Path.Combine(AppContext.BaseDirectory, "Docs", fileName);
        if (!File.Exists(path))
        {
            DocumentPanel.Children.Add(CreateParagraph("متن این بخش در فایل نصب پیدا نشد.", 12, FontWeights.SemiBold));
            return;
        }

        try
        {
            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("<div", StringComparison.OrdinalIgnoreCase) || line.Equals("</div>", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (line.StartsWith("### ")) AddHeading(line[4..], 14, 14, 5);
                else if (line.StartsWith("## ")) AddHeading(line[3..], 16, 18, 6);
                else if (line.StartsWith("# ")) AddHeading(line[2..], 22, 2, 14);
                else if (line.StartsWith("- ")) AddListItem(line[2..], numbered: false);
                else if (NumberedPattern.IsMatch(line)) AddListItem(NumberedPattern.Replace(line, string.Empty), numbered: true);
                else AddParagraph(line);
            }
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write($"Rendering product document {fileName}", exception);
            DocumentPanel.Children.Add(CreateParagraph("نمایش این بخش ممکن نشد.", 12, FontWeights.SemiBold));
        }
    }

    private void AddHeading(string text, double size, double top, double bottom)
    {
        var block = CreateParagraph(CleanMarkup(text), size, FontWeights.SemiBold);
        block.Foreground = (Brush)FindResource(size >= 20 ? "BrandDarkBrush" : "InkBrush");
        block.Margin = new Thickness(0, top, 0, bottom);
        DocumentPanel.Children.Add(block);
    }

    private void AddParagraph(string text)
    {
        var block = new TextBlock
        {
            FontSize = 10.8,
            LineHeight = 21,
            TextWrapping = TextWrapping.Wrap,
            Foreground = (Brush)FindResource("InkBrush"),
            Margin = new Thickness(0, 0, 0, 10)
        };
        AddInlines(block, text);
        DocumentPanel.Children.Add(block);
    }

    private void AddListItem(string text, bool numbered)
    {
        var row = new Grid { Margin = new Thickness(0, 0, 0, 7) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        var marker = new Border
        {
            Width = numbered ? 17 : 6,
            Height = numbered ? 17 : 6,
            CornerRadius = new CornerRadius(numbered ? 8.5 : 3),
            Background = (Brush)FindResource(numbered ? "SoftBrandBrush" : "BrandBrush"),
            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
            VerticalAlignment = System.Windows.VerticalAlignment.Top,
            Margin = new Thickness(0, numbered ? 1 : 7, 0, 0)
        };
        Grid.SetColumn(marker, 0);
        var block = new TextBlock
        {
            FontSize = 10.5,
            LineHeight = 20,
            TextWrapping = TextWrapping.Wrap,
            Foreground = (Brush)FindResource("InkBrush")
        };
        AddInlines(block, text);
        Grid.SetColumn(block, 1);
        row.Children.Add(marker);
        row.Children.Add(block);
        DocumentPanel.Children.Add(row);
    }

    private void AddInlines(TextBlock block, string text)
    {
        text = text.Replace("**", string.Empty).Replace("`", string.Empty);
        int cursor = 0;
        foreach (Match match in LinkPattern.Matches(text))
        {
            if (match.Index > cursor) block.Inlines.Add(new Run(text[cursor..match.Index]));
            string url = match.Groups[2].Value;
            var link = new Hyperlink(new Run(match.Groups[1].Value))
            {
                Foreground = (Brush)FindResource("BrandDarkBrush"),
                NavigateUri = new Uri(url)
            };
            link.RequestNavigate += (_, args) =>
            {
                try { Process.Start(new ProcessStartInfo(args.Uri.AbsoluteUri) { UseShellExecute = true }); }
                catch { }
            };
            block.Inlines.Add(link);
            cursor = match.Index + match.Length;
        }
        if (cursor < text.Length) block.Inlines.Add(new Run(text[cursor..]));
    }

    private static TextBlock CreateParagraph(string text, double size, FontWeight weight) => new()
    {
        Text = text,
        FontSize = size,
        FontWeight = weight,
        TextWrapping = TextWrapping.Wrap
    };

    private static string CleanMarkup(string text) => text.Replace("**", string.Empty).Replace("`", string.Empty);
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        Close();
        e.Handled = true;
    }
}
