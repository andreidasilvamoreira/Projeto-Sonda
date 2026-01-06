using System.Text;
using System.Text.Json;
using LumaSync.Models;

namespace LumaSync.Services
{
    public class JobService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public JobService(HttpClient http, string baseUrl){
            _http = http;
            _baseUrl = baseUrl;
        }

        public async Task ExecutarTrabalhosAsync(Dictionary<string, Tuple<long, long, Sonda>> dadosSincronizados)
        {
            while (true)
            {
                HttpResponseMessage jobResposta = await _http.PostAsync(_baseUrl + "api/job/take", null);
                string jobJsonString = await jobResposta.Content.ReadAsStringAsync();
                JobResposta? jobResult = JsonSerializer.Deserialize<JobResposta>(jobJsonString);

                if (jobResult?.job == null)
                {
                    Console.WriteLine("\nNenhum job restante. Fim!");
                    break;
                }

                Job job = jobResult.job;
                if (string.IsNullOrEmpty(job.sondaName))
                {
                    Console.WriteLine("Job inválido, sem o nome da sonda.");
                    break;
                }

                Console.WriteLine($"\n🧩 Novo job: {job.id} (Sonda: {job.sondaName})");

                if (!dadosSincronizados.ContainsKey(job.sondaName))
                {
                    Console.WriteLine($"Sonda {job.sondaName} não encontrada.");
                    break;
                }

                var info = dadosSincronizados[job.sondaName];
                long tempoAtualDaSonda = DateTimeOffset.UtcNow.Ticks + info.Item1;
                string tempoTraduzido = EncodeTimestamp(tempoAtualDaSonda, info.Item3.encoding ?? "Iso8601");

                var checkBody = new { sondaAgora = tempoTraduzido, tempoIdaVolta = info.Item2 };
                HttpResponseMessage checkResponse = await _http.PostAsync(
                    _baseUrl + $"api/job/{job.id}/check",
                    new StringContent(JsonSerializer.Serialize(checkBody), Encoding.UTF8, "application/json")
                );

                string checkResultJson = await checkResponse.Content.ReadAsStringAsync();
                BaseResponse? checkResult = JsonSerializer.Deserialize<BaseResponse>(checkResultJson);

                Console.WriteLine($"📡 Resultado: {checkResult?.code} - {checkResult?.message}");

                if (checkResult?.code == "Fail" || checkResult?.code == "Unauthorized")
                {
                    Console.WriteLine("Falha detectada, reiniciando teste!");
                    break;
                }

                if (checkResult?.code == "Done")
                {
                    Console.WriteLine("\nParabéns! Você concluiu o teste com sucesso!");
                    break;
                }
            }
        }

        private string EncodeTimestamp(long ticks, string encoding)
        {
            switch (encoding)
            {
                case "Iso8601":
                    return new DateTimeOffset(ticks, TimeSpan.Zero).ToString("yyyy-MM-ddTHH:mm:ss.fffffff+00:00");
                case "Ticks":
                    return ticks.ToString();
                case "TicksBinary":
                    return Convert.ToBase64String(BitConverter.GetBytes(ticks));
                case "TicksBinaryBigEndian":
                    return Convert.ToBase64String(BitConverter.GetBytes(ticks).Reverse().ToArray());
                default:
                    throw new Exception($"Encoding {encoding} não suportado");
            }
        }
    }
}
