using System.Text;
using System.Text.Json;

namespace LumaSync.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly string _urlBase;

        public AuthService(HttpClient http, string urlBase)
        {
            _http = http;
            _urlBase = urlBase;
        }

        public async Task<string?> ObterTokenAsync()
        {
            var newBody = new
            {
                username = "Andrei",
                email = "meu.email.de.teste@hotmail.com"
            };

            var bodyinJson = new StringContent(JsonSerializer.Serialize(newBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _http.PostAsync(_urlBase + "api/start", bodyinJson);
            string resultado = await response.Content.ReadAsStringAsync();

            var startJson = JsonSerializer.Deserialize<Token>(resultado);

            return startJson?.accessToken;
        }

        private class Token
        {
            public string? accessToken { get; set; }
        }
    }
}
