using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System;
using System.Diagnostics;
using System.Linq; // Adicione este using se necessário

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
                    lbl_coords.Text = $"Lat: {local.Latitude} | Lon: {local.Longitude}";

                    var places = await Geocoding.Default.GetPlacemarksAsync(local.Latitude, local.Longitude);
                    var place = places?.FirstOrDefault();

                    if (place != null)
                    {
                        txt_cidade.Text = place.Locality;
                        await Button_Clicked_Previsao(sender, e); // Corrigido: adicionado await e método implementado abaixo
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro Real", ex.Message, "OK");
            }
        }

        // Adicione este método para corrigir o erro CS0103
        private async Task Button_Clicked_Previsao(object sender, EventArgs e)
        {
            // Implemente aqui a lógica para buscar a previsão do tempo
            await DisplayAlert("Previsão", "Função de previsão chamada.", "OK");
        }
    }
}