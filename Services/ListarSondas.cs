using System.Net.Http.Headers;
using System.Text.Json;
using LumaSync.Models;

namespace LumaSync.Services
{
    public class SondaService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public SondaService(HttpClient http, string baseUrl)
        {
            _http = http;
            _baseUrl = baseUrl;
        }

        public async Task<List<Sonda>> ListarSondasAsync(string tokenDeAcesso)
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenDeAcesso);

            HttpResponseMessage sondasResponse = await _http.GetAsync(_baseUrl + "api/probe");
            string sondasJsonString = await sondasResponse.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            SondasResponse? sondasJson = JsonSerializer.Deserialize<SondasResponse>(sondasJsonString, options);

            if (sondasJson?.sondas == null || sondasJson.sondas.Length == 0)
            {
                Console.WriteLine("Nenhuma sonda encontrada.");
                return new List<Sonda>();
            }

            foreach (Sonda sonda in sondasJson.sondas)
            {
                Console.WriteLine($"Sonda: {sonda.name}, ID: {sonda.id}, Encoding: {sonda.encoding}");
            }

            return sondasJson.sondas.ToList();
        }
    }
}
