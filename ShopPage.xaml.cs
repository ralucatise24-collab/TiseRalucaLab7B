﻿using Plugin.LocalNotification;
using TiseRalucaLab7.Models;
using Microsoft.Maui.ApplicationModel; // Necesar pentru Map și MapLaunchOptions
using Microsoft.Maui.Devices.Sensors;  // Necesar pentru Location
namespace TiseRalucaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    } 
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;

        // 1. Geocoding (Sărim peste el pe Windows ca să nu crape aici)
        IEnumerable<Location> locations = null;
        if (DeviceInfo.Platform != DevicePlatform.WinUI)
        {
            try
            {
                locations = await Geocoding.GetLocationsAsync(address);
            }
            catch (Exception) { }
        }

        var shoplocation = locations?.FirstOrDefault();

        // 2. Fallback: Dacă nu avem locație (ex: suntem pe Windows), punem coordonate fixe
        if (shoplocation == null)
        {
            shoplocation = new Location(46.7712, 23.5855); // Coordonate hardcodate
        }

        // 3. Calcul distanță și NOTIFICARE
        // Facem asta ÎNAINTE de a deschide harta, ca să fim siguri că notificarea apare
        var myLocation = new Location(46.7731796289, 23.6213886738);
        var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

        // C# - guard + fail-safe
        if (distance < 15)
        {
            // === VERIFICARE PERMISIUNE (NOU) ===
            if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
            {
                await LocalNotificationCenter.Current.RequestNotificationPermission();
            }

            var request = new NotificationRequest
            {
                NotificationId = 1337, // Un ID unic
                Title = "Ai de facut cumparaturi!",
                Description = address,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1) // Notificare după 1 secundă
                }
            };

            try
            {
                // Skip notifying on WinUI if you haven't configured packaging / AUMID
                if (DeviceInfo.Platform == DevicePlatform.WinUI)
                {
                    System.Diagnostics.Debug.WriteLine("Skipping local notification on WinUI (no AUMID).");
                }
                else
                {
                    await LocalNotificationCenter.Current.Show(request);
                }
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                // Log and continue — prevents crash when Windows API isn't available
                System.Diagnostics.Debug.WriteLine($"Notification failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Notification error: {ex.Message}");
            }
        }

        // 4. Deschidere Hartă (Codul "Teoretic Corect")
        // Folosim try-catch pentru ca eroarea de Windows (lipsă token) să nu oprească aplicația
        try
        {
            var options = new MapLaunchOptions
            {
                Name = "Magazinul meu preferat"
            };

            // Asta este linia care ar merge pe un Windows configurat corect
            // La tine va da eroare, dar 'catch'-ul o va prinde.
            await Map.OpenAsync(shoplocation, options);
        }
        catch (Exception ex)
        {
            // Aici ajunge codul pe Windows-ul tău.
            // Opțional: Poți afișa un mesaj ca să știi că s-a încercat deschiderea
            System.Diagnostics.Debug.WriteLine($"Harta nu s-a putut deschide: {ex.Message}");
        }
    }
}