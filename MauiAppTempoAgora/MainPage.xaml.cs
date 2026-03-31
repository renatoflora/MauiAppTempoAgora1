using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.Maui.Controls;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Aviso", "Acesso à localização negado.", "OK");
                    return;
                }

                var request = new GeolocationRequest(GeolocationAccuracy.Low, TimeSpan.FromSeconds(10));
                Location? local = await Geolocation.Default.GetLocationAsync(request);

                if (local != null)
                {
                    lbl_coords.Text = $"Lat: {local.Latitude:F4} | Lon: {local.Longitude:F4}";

                    var places = await Geocoding.Default.GetPlacemarksAsync(local.Latitude, local.Longitude);
                    var place = places?.FirstOrDefault();

                    if (place != null)
                    {
                        txt_cidade.Text = place.Locality ?? place.SubAdminArea;

                        if (string.IsNullOrEmpty(txt_cidade.Text))
                        {
                            txt_cidade.Text = "Cidade não identificada";
                        }

                        // AQUI: Chamamos o método sem o 'await' porque ele agora é 'void'
                        Button_Clicked_Previsao(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro Real", ex.Message, "OK");
            }
        }

        // IMPORTANTE: Mudamos para 'async void' para o XAML reconhecer o evento de clique
        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_cidade.Text)) return;

                Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                if (t != null)
                {
                    string dados_previsao = $"🌅 Nascer do Sol: {t.sunrise} \n" +
                                            $"🌇 Por do Sol: {t.sunset} \n" +
                                            $"🌡️ Temp Máx: {t.temp_max}°C \n" +
                                            $"☁️ Condição: {t.description} \n" +
                                            $"🌬️ Vento: {t.speed} \n" +
                                            $"👁️ Visibilidade: {t.visibility}m";

                    lbl_res.Text = dados_previsao;

                    if (t is IHasCoordinates coords)
                    {
                        string lat = coords.Latitude.ToString().Replace(",", ".");
                        string lon = coords.Longitude.ToString().Replace(",", ".");
                        wv_mapa.Source = $"https://embed.windy.com/embed.html?type=map&location=coordinates&lat={lat}&lon={lon}";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro na previsão: {ex.Message}");
            }
        }
    }
}