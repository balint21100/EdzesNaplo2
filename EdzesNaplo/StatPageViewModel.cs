using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microcharts;
using SkiaSharp;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdzesNaplo
{
    public enum ChartViewMode { Weekly, Monthly }
    public partial class StatPageViewModel : ObservableObject
    {

        private readonly SQLITEDatabase database;

        [ObservableProperty]
        ChartViewMode currentMode = ChartViewMode.Weekly; 

        [ObservableProperty]
        string toggleButtonText = "Havi Nézetre Váltás";

        [ObservableProperty]
        string chartTitle = "Heti Edzés Eloszlás (Utolsó 7 nap)";

        [ObservableProperty]
        Chart chart;

        [ObservableProperty]
        int totalEdzesCount; // Összes edzés száma

        [ObservableProperty]
        string lastEdzesDate; // Utolsó edzés dátuma

        // Egy lista az egyszerű összesítéshez (pl. listában megjeleníteni az elmúlt 7 nap edzéseit)
        public ObservableCollection<string> SummaryData { get; set; }

        public StatPageViewModel(SQLITEDatabase database)
        {
            this.database = database;
            SummaryData = new ObservableCollection<string>();
        }

        
            [RelayCommand]
            async Task ToggleChartMode()
            {
                // Nézet váltása
                CurrentMode = CurrentMode == ChartViewMode.Weekly ? ChartViewMode.Monthly : ChartViewMode.Weekly;

                // Gomb szövegének frissítése
                ToggleButtonText = CurrentMode == ChartViewMode.Weekly ? "Havi Nézetre Váltás" : "Heti Nézetre Váltás";

                // Adatok aszinkron újratöltése az új nézetnek megfelelően
                // A hívás itt teljesen aszinkron kell, hogy legyen!
                await InitializeAsync();
            }
        

        [RelayCommand]
        public async Task InitializeAsync()
        {
            try
            {
                var edzesek = await database.GetEdzesAsync();

                // 1. Statisztikák kiszámítása
                TotalEdzesCount = edzesek.Count;
                var latest = edzesek.OrderByDescending(e => e.Date).FirstOrDefault();
                LastEdzesDate = latest != null ? latest.Date.ToShortDateString() : "Nincs rögzített edzés";

                // GRAFIKON ADATOK GENERÁLÁSA
                var entries = new List<ChartEntry>();
                var colors = new List<SKColor> { SKColors.DodgerBlue, SKColors.LightGreen, SKColors.OrangeRed, SKColors.YellowGreen, SKColors.MediumPurple, SKColors.SteelBlue, SKColors.DarkSlateGray };
                int colorIndex = 0;

                if (CurrentMode == ChartViewMode.Weekly)
                {
                    // Cím beállítása a XAML Label-hez
                    ChartTitle = "Heti Edzés Eloszlás (Utolsó 7 nap)";

                    var last7Days = Enumerable.Range(0, 7)
                        .Select(i => DateTime.Today.AddDays(-i).Date)
                        .OrderBy(d => d)
                        .ToList();

                    foreach (var day in last7Days)
                    {
                        var count = edzesek.Count(e => e.Date.Date == day);
                        entries.Add(new ChartEntry(count)
                        {
                            Label = day.ToString("ddd"),
                            ValueLabel = count.ToString(),
                            Color = colors[colorIndex++ % colors.Count]
                        });
                    }

                    Chart = new BarChart
                    {
                        Entries = entries,
                        LabelOrientation = Orientation.Horizontal,
                        ValueLabelOrientation = Orientation.Horizontal,
                        LabelTextSize = 20f, // Csak egy beállítás maradt
                        ValueLabelTextSize = 20f,
                        MinValue = 0,
                    };
                }
                else // ChartViewMode.Monthly
                {
                    // Cím beállítása a XAML Label-hez
                    ChartTitle = "Havi Edzés Eloszlás (Utolsó 6 hónap)";

                    var edzesekByMonth = edzesek
                        .GroupBy(e => new { e.Date.Year, e.Date.Month })
                        .Select(g => new {
                            Year = g.Key.Year,
                            Month = g.Key.Month,
                            Count = g.Count(),
                            Label = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yy")
                        })
                        .OrderByDescending(m => m.Year).ThenByDescending(m => m.Month)
                        .Take(6)
                        .OrderBy(m => m.Year).ThenBy(m => m.Month)
                        .ToList();

                    foreach (var monthData in edzesekByMonth)
                    {
                        entries.Add(new ChartEntry(monthData.Count)
                        {
                            Label = monthData.Label,
                            ValueLabel = monthData.Count.ToString(),
                            Color = colors[colorIndex++ % colors.Count]
                        });
                    }

                    Chart = new LineChart
                    {
                        Entries = entries,
                        LabelOrientation = Orientation.Horizontal,
                        ValueLabelOrientation = Orientation.Horizontal,
                        LabelTextSize = 20f, // Csak egy beállítás maradt
                        ValueLabelTextSize = 20f,
                        MinValue = 0,
                    };
                }

                // 2. Összefoglaló lista frissítése (Main Threaden)
                Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(() =>
                {
                    SummaryData.Clear();
                    SummaryData.Add($"Összes rögzített edzés: {TotalEdzesCount} db");
                    SummaryData.Add($"Utolsó edzés dátuma: {LastEdzesDate}");

                    var edzesekWithLocation = edzesek.Count(e => e.Latitude != 0 || e.Longitude != 0);
                    SummaryData.Add($"Edzések száma helymeghatározással: {edzesekWithLocation} db");
                });
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba",
                    $"Nem sikerült betölteni a statisztikákat: {ex.Message}",
                    "OK");
            }
        }

        [RelayCommand]
        async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
