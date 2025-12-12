using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using System.Windows.Input;

namespace EdzesNaplo
{
    [QueryProperty(nameof(Editededzes), "savededzes")]
    public partial class MainPageViewModel : ObservableObject
    {
        private SQLITEDatabase database;
        public ObservableCollection<Edzes> Edzesek { get; set; }
        [ObservableProperty]
        DateTime currentDate = DateTime.Now;
        public Edzes? Selectededzes { get; set; }
        public Edzes Editededzes
        {
            set
            {
                Microsoft.Maui.Controls.Application.Current.Dispatcher.Dispatch(() =>
                {
                    if (Selectededzes != null)
                    {
                        Edzesek.Remove(Selectededzes);
                    }
                    Edzesek.Add(value);
                });
            }
        }

        string filePath = Path.Combine(FileSystem.Current.AppDataDirectory, "edzes.json");

        public MainPageViewModel(SQLITEDatabase database)
        {
            this.database = database;
            Edzesek = new ObservableCollection<Edzes>();
        }
        [RelayCommand]
        async Task NewEdzesAsync()
        {
            Selectededzes = null;
            var param = new ShellNavigationQueryParameters()
            {
                {"editedzes", new Edzes() }
            };
            await Shell.Current.GoToAsync(nameof(AddPage), param);
        }
        [RelayCommand]
        async Task EditEdzesAsync()
        {
            if (Selectededzes != null)
            {
                // adat továbbítása az oldalnak, ahova átnavigálunk
                var param = new ShellNavigationQueryParameters()
                {
                    {"editedzes", Selectededzes.GetCopy() }
                };
                await Shell.Current.GoToAsync(nameof(AddPage), param);
            }
            else
            {
                WeakReferenceMessenger.Default.Send("Select an item to edit!");
            }
        }


        public async Task InitializeAsync()
        {
            try
            {
                var edzesList = await database.GetEdzesAsync();
                Edzesek.Clear();
                
                edzesList.ForEach(e => Edzesek.Add(e));
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba",
                    $"Nem sikerült betölteni az adatokat: {ex.Message}",
                    "OK");
            }
        }

        [RelayCommand]
        async Task DeleteEdzes()
        {
            if (Selectededzes == null)
            {
                await Application.Current.MainPage.DisplayAlert("Figyelem",
                    "Kérlek, válassz ki egy edzést a listából a törléshez!",
                    "OK");
                return;
            }

            bool answer = await Application.Current.MainPage.DisplayAlert("Törlés megerősítése",
                $"Biztosan törölni szeretnéd a(z) '{Selectededzes.Title}' edzést?",
                "Igen", "Mégsem");

            if (answer)
            {
                await database.DeleteEdzesAsync(Selectededzes);

                Edzesek.Remove(Selectededzes);

                Selectededzes = null;
            }
        }

        [RelayCommand]
        async Task GoToStatPage()
        {
            await Shell.Current.GoToAsync(nameof(StatPage));
        }

        [RelayCommand]
        async Task ShareEdzesAsync()
        {
            if (Selectededzes == null)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", "Válassz ki egy edzést a megosztáshoz!", "OK");
                return;
            }

            
            string shareText = $"Edzésnapló bejegyzés:\n" +
                               $"Cím: {Selectededzes.Title}\n" +
                               $"Dátum: {Selectededzes.Date.ToShortDateString()}\n" +
                               $"Részletek: {Selectededzes.Details}\n" +
                               $"Megjegyzés: {Selectededzes.Comment}";

            try
            {
                
                await Share.RequestAsync(new ShareTextRequest
                {
                    Text = shareText,
                    Title = $"Edzés megosztása: {Selectededzes.Title}"
                });
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba",
                    $"Nem sikerült elindítani a megosztást: {ex.Message}",
                    "OK");
            }
        }
    }
}
