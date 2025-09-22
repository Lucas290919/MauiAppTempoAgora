using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            string chave = "3e759e59a07ec4c1d8fe1c0c933b623e";
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();

                    var rascunho = JObject.Parse(json);

                    DateTimeOffset sunriseOffset = DateTimeOffset.FromUnixTimeSeconds((long)rascunho["sys"]["sunrise"]);
                    DateTimeOffset sunsetOffset = DateTimeOffset.FromUnixTimeSeconds((long)rascunho["sys"]["sunset"]);

                    t = new()
                    {
                        lat = (double)rascunho["coord"]["lat"],
                        lon = (double)rascunho["coord"]["lon"],
                        description = (string)rascunho["weather"][0]["description"],
                        main = (string)rascunho["weather"][0]["main"],
                        temp_min = (double)rascunho["main"]["temp_min"],
                        temp_max = (double)rascunho["main"]["temp_max"],
                        speed = (double)rascunho["wind"]["speed"],
                        visibility = (int)rascunho["visibility"],
                        sunrise = sunriseOffset.ToLocalTime().ToString(),
                        sunset = sunsetOffset.ToLocalTime().ToString()

                    };//fecha objeto do tempo
                }
                else if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cidade Não encontrada");
                }

            } // fecha o laço string
            return t;
        }
    }
}
