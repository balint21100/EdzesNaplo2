using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Devices.Sensors;
using System.Text;
using System.Threading.Tasks;

namespace EdzesNaplo
{
    [QueryProperty(nameof(Edzes), "editedzes")]
    public partial class AddPageViewModel : ObservableObject
    {
        private readonly SQLITEDatabase database;
        [ObservableProperty]
        Edzes edzes;

        public AddPageViewModel(SQLITEDatabase database)
        {
            this.database = database;
        }

        [RelayCommand]
        async Task Save()
        {
            if (Edzes == null || string.IsNullOrWhiteSpace(Edzes.Title))
            {
                // Figyelmeztetés küldése a felhasználónak
                await Application.Current.MainPage.DisplayAlert(
                    "Hiányzó adat",
                    "Az edzés címe (Title) kötelező!",
                    "OK");
                return; // Kilépés a metódusból, mentés nélkül
            }

            // 2. MENTÉSI LOGIKA (a már működő kód)
            try
            {
                if (Edzes.Id == 0)
                {
                    await database.CreateEdzesAsync(Edzes);
                }
                else
                {
                    await database.UpdateEdzesAsync(Edzes);
                }

                // 3. NAVIGÁCIÓ (a működő kód)
                var param = new ShellNavigationQueryParameters()
        {
            {"savededzes", Edzes }
        };
                await Shell.Current.GoToAsync($"..", param);
            }
            catch (Exception ex)
            {
                // Itt jön a Hibakezelés (lásd lentebb)
                await Application.Current.MainPage.DisplayAlert("Hiba történt",
                    $"Nem sikerült menteni az adatbázisba: {ex.Message}",
                    "OK");
            }

        }

        [RelayCommand]
        async Task GetLocationAsync()
        {
            try
            {
                
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                    {
                        await Application.Current.MainPage.DisplayAlert("Engedély megtagadva",
                            "Kérjük, engedélyezze a helymeghatározást a beállításokban.",
                            "OK");
                        return;
                    }
                }

                
                var location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Low,
                    Timeout = TimeSpan.FromSeconds(10)
                });

                if (location != null)
                {
                    
                    Edzes.Latitude = location.Latitude;
                    Edzes.Longitude = location.Longitude;

                    await Application.Current.MainPage.DisplayAlert("Hely rögzítve",
                        $"Pozíció: Lat {location.Latitude:N4}, Lon {location.Longitude:N4}",
                        "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Hiba", "Nem sikerült lekérni a helyet.", "OK");
                }
            }
            catch (Exception ex)
            {
               
                await Application.Current.MainPage.DisplayAlert("Helymeghatározási hiba",
                    $"Hiba történt a hely lekérésekor: {ex.Message}",
                    "OK");
            }
        }
    }
}
