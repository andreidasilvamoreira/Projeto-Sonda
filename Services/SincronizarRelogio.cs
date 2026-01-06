using LumaSync.Models;
using System.Text.Json;

namespace LumaSync.Services
{
    public class SincronizarRelogioService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public SincronizarRelogioService(HttpClient http, string baseUrl)
        {
            _http = http;
            _baseUrl = baseUrl;
        }

        public async Task<Tuple<long, long>> SincronizarSondaAsync(Sonda sonda)
        {
            long t0 = DateTimeOffset.UtcNow.Ticks;
            var resposta = await _http.PostAsync(_baseUrl + $"api/probe/{sonda.id}/sync", null);
            long t3 = DateTimeOffset.UtcNow.Ticks;

            string json = await resposta.Content.ReadAsStringAsync();

            var resultado = JsonSerializer.Deserialize<SyncResponse>(json);

            if (resultado?.code != "Success")
                throw new Exception($"Erro Sync {sonda.name}: {resultado?.code} - {resultado?.message}");

            long t1 = DecodeTimestamp(resultado.t1 ?? "0", sonda.encoding ?? "Iso8601");
            long t2 = DecodeTimestamp(resultado.t2 ?? "0", sonda.encoding ?? "Iso8601");

            long offset = ((t1 - t0) + (t2 - t3)) / 2;
            long roundTrip = (t3 - t0) - (t2 - t1);

            Console.WriteLine($"↔ Offset: {new TimeSpan(offset).TotalMilliseconds:F3} ms, RT: {new TimeSpan(roundTrip).TotalMilliseconds:F3} ms");

            return new Tuple<long, long>(offset, roundTrip);
        }

        private long DecodeTimestamp(string value, string encoding)
        {
            switch (encoding)
            {
                case "Iso8601": return DateTimeOffset.Parse(value).Ticks;
                case "Ticks": return long.Parse(value);
                case "TicksBinary": return BitConverter.ToInt64(Convert.FromBase64String(value), 0);
                case "TicksBinaryBigEndian": return BitConverter.ToInt64(Convert.FromBase64String(value).Reverse().ToArray(), 0);
                default: throw new Exception($"Encoding {encoding} não suportado");
            }
        }
    }
}
