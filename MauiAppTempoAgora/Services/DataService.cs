using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace MauiAppTempoAgora.Services
{
    public static class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;
            string chave = "dd28a343";
            string url = $"https://api.hgbrasil.com/weather?key={chave}&city_name={cidade}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    HttpResponseMessage resp = await client.GetAsync(url);

                    if (resp.IsSuccessStatusCode)
                    {
                        string json = await resp.Content.ReadAsStringAsync();
                        var rascunho = JObject.Parse(json);

                        // --- PARTE 2: Verificando se a cidade foi encontrada ---
                        // A HG Brasil retorna "valid_key": true mas pode não achar a cidade
                        if (rascunho["results"] == null || (string)rascunho["results"]["city"] == null)
                        {
                            await Shell.Current.DisplayAlert("Aviso", "Cidade não encontrada. Verifique o nome digitado.", "OK");
                            return null;
                        }

                        var dados = rascunho["results"];

                        // Limpeza do Vento (que já está funcionando!)
                        string ventoTexto = (string?)dados["wind_speedy"] ?? "0";
                        string apenasNumero = ventoTexto.Replace(" km/h", "").Trim();
                        double.TryParse(apenasNumero, CultureInfo.InvariantCulture, out var v);

                        t = new Tempo()
                        {
                            description = (string)dados["description"],
                            speed = v,
                            temp_max = (double)dados["temp"],
                            sunrise = (string)dados["sunrise"],
                            sunset = (string)dados["sunset"],
                            city = (string)dados["city"],
                            visibility = 10000
                        };
                    }
                }
            }
            // --- PARTE 2: Alerta quando o usuário estiver SEM INTERNET ---
            catch (HttpRequestException)
            {
                await Shell.Current.DisplayAlert("Sem Conexão", "Não foi possível conectar ao servidor. Verifique sua internet!", "OK");
                return null;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Erro Técnico", "Ocorreu um erro inesperado: " + ex.Message, "OK");
            }

            return t;
        }
    }
}