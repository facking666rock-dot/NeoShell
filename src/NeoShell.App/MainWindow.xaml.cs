using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using NeoShell.App.Services;

namespace NeoShell.App;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly SystemMetricsService _metrics = new();
    private DateTime _displayedMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => RefreshDashboard();
        _timer.Start();
        RefreshDashboard();
        RenderCalendar();
    }

    private void RefreshDashboard()
    {
        var now = DateTime.Now;
        ClockText.Text = now.ToString("HH:mm:ss");
        DateText.Text = now.ToString("dddd, d MMMM yyyy", new CultureInfo("ru-RU"));

        var (cpu, ram) = _metrics.Read();
        CpuText.Text = $"{cpu:0}%";
        RamText.Text = $"{ram:0}%";
        CpuBar.Value = cpu;
        RamBar.Value = ram;
    }

    private void RenderCalendar()
    {
        MonthText.Text = _displayedMonth.ToString("MMMM yyyy", new CultureInfo("ru-RU"));
        CalendarGrid.Children.Clear();

        string[] days = ["Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"];
        foreach (var day in days)
        {
            CalendarGrid.Children.Add(new TextBlock
            {
                Text = day,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 169, 188)),
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 7)
            });
        }

        int offset = ((int)_displayedMonth.DayOfWeek + 6) % 7;
        int daysInMonth = DateTime.DaysInMonth(_displayedMonth.Year, _displayedMonth.Month);

        for (int i = 0; i < 42; i++)
        {
            int dayNumber = i - offset + 1;
            var cell = new Border
            {
                CornerRadius = new CornerRadius(7),
                Margin = new Thickness(2),
                Padding = new Thickness(3),
                Background = Brushes.Transparent
            };

            if (dayNumber >= 1 && dayNumber <= daysInMonth)
            {
                bool isToday = _displayedMonth.Year == DateTime.Today.Year &&
                               _displayedMonth.Month == DateTime.Today.Month &&
                               dayNumber == DateTime.Today.Day;
                if (isToday)
                    cell.Background = new SolidColorBrush(Color.FromRgb(49, 112, 184));

                cell.Child = new TextBlock
                {
                    Text = dayNumber.ToString(),
                    Foreground = new SolidColorBrush(Color.FromRgb(241, 245, 251)),
                    FontSize = 11,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
            }

            CalendarGrid.Children.Add(cell);
        }
    }

    private void PreviousMonth_Click(object sender, RoutedEventArgs e)
    {
        _displayedMonth = _displayedMonth.AddMonths(-1);
        RenderCalendar();
    }

    private void NextMonth_Click(object sender, RoutedEventArgs e)
    {
        _displayedMonth = _displayedMonth.AddMonths(1);
        RenderCalendar();
    }

    private static void Launch(string file)
    {
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить {file}.\n{ex.Message}",
                "NeoShell", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Explorer_Click(object sender, RoutedEventArgs e) => Launch("explorer.exe");
    private void Settings_Click(object sender, RoutedEventArgs e) => Launch("ms-settings:");
    private void Notepad_Click(object sender, RoutedEventArgs e) => Launch("notepad.exe");
    private void Home_Click(object sender, RoutedEventArgs e) => RenderCalendar();
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        base.OnClosed(e);
    }
}
