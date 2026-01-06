using LumaSync.Models;
using LumaSync.Services;

class Program
{
    static async Task Main()
    {
        string urlBase = "https://luma.lacuna.cc/";
        HttpClient http = new HttpClient();

        // Passo 1 - pegar accessToken
        var authService = new AuthService(http, urlBase);
        string? tokenDeAcesso = await authService.ObterTokenAsync();

        if (tokenDeAcesso == null)
        {
            Console.WriteLine("Falha ao obter token.");
            return;
        }

        // Passo 2 - listar sondas
        SondaService sondaService = new SondaService(http, urlBase);
        List<Sonda> sondas = await sondaService.ListarSondasAsync(tokenDeAcesso);

        Console.WriteLine($"\nTotal de sondas encontradas: {sondas.Count}");

        // Passo 3 sincronizar relógios
        var dadosSincronizados = new System.Collections.Generic.Dictionary<string, Tuple<long, long, Sonda>>();
        var sincronizarRelogioService = new SincronizarRelogioService(http, urlBase);

        foreach (Sonda sonda in sondas)
        {
            if (string.IsNullOrEmpty(sonda.name))
                continue;

            Console.WriteLine($"\nSincronizando {sonda.name}...");
            long diferencaTempoTotal = 0;
            long tempoIdaVoltaTime = 0;
            int tentativas = 0;
            bool sincronizado = false;

            while (tentativas < 10)
            {
                tentativas++;

                Tuple<long, long> resultado = await sincronizarRelogioService.SincronizarSondaAsync(sonda);
                long diferencaTempo = resultado.Item1;
                long tempoIdaVolta = resultado.Item2;

                diferencaTempoTotal += diferencaTempo;
                tempoIdaVoltaTime = tempoIdaVolta;

                double offsetMs = Math.Abs(new TimeSpan(diferencaTempo).TotalMilliseconds);

                if (offsetMs < 5)
                {
                    Console.WriteLine($" {sonda.name} sincronizada com sucesso após {tentativas} tentativas! Offset: {offsetMs:F3} ms");
                    sincronizado = true;
                    break;
                }
                else
                {
                    Console.WriteLine($" Tentativa {tentativas}: offset alto ({offsetMs:F3} ms), tentando novamente...");
                }
            }

            if (!sincronizado)
            {
                Console.WriteLine($" Falha ao sincronizar {sonda.name} após {tentativas} tentativas.");
            }


            dadosSincronizados[sonda.name] = new Tuple<long, long, Sonda>(diferencaTempoTotal, tempoIdaVoltaTime, sonda);
        }

        var jobService = new JobService(http, urlBase);
        await jobService.ExecutarTrabalhosAsync(dadosSincronizados);

    }

    class StartResponse
    {
        public string? code { get; set; }
        public string? message { get; set; }
        public string? accessToken { get; set; }
    }
}
