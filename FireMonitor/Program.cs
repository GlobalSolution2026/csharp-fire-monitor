using FireMonitor.Models;
using FireMonitor.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FireMonitor;

public class Program
{
    public static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();

        services.Configure<ConfiguracaoNasa>(configuration.GetSection(ConfiguracaoNasa.Secao));
        services.AddHttpClient<IServicoNasa, ServicoNasa>();
        services.AddSingleton<ArmazenamentoDados>();

        var provider = services.BuildServiceProvider();

        var nasa = provider.GetRequiredService<IServicoNasa>();
        var store = provider.GetRequiredService<ArmazenamentoDados>();

        await Executar(nasa, store);
    }

    private static async Task Executar(IServicoNasa nasa, ArmazenamentoDados store)
    {
        Console.WriteLine("=== FIRE MONITOR BRASIL ===");
        Console.WriteLine("Dados: NASA FIRMS | VIIRS S-NPP");
        Console.WriteLine();

        try
        {
            Console.Write("Atualizando dados de satelite... ");
            var novos = await nasa.BuscarDadosAsync();
            var salvos = await store.AdicionarNovosAsync(novos);
            Console.WriteLine($"{salvos} novos registros.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"aviso: {ex.Message}");
            Console.WriteLine("Usando dados existentes.");
        }

        Console.WriteLine();
        Console.WriteLine("Comandos: digite estado (nome/sigla) | 'listar' | '0' sair");
        Console.WriteLine();

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLower();
            if (input == "0") break;
            if (string.IsNullOrWhiteSpace(input)) continue;

            if (input is "listar" or "lista")
            {
                ListarEstados();
                continue;
            }

            var estadoInfo = EstadosBrasil.Todos.FirstOrDefault(s =>
                s.Nome.Equals(input, StringComparison.OrdinalIgnoreCase) ||
                s.Sigla.Equals(input, StringComparison.OrdinalIgnoreCase));

            if (estadoInfo is null)
            {
                Console.WriteLine($"Estado '{input}' nao encontrado. Digite 'listar' para ver todos.");
                Console.WriteLine();
                continue;
            }

            var todos = await store.CarregarTodosAsync();
            var focos = todos
                .Where(f => EstadosBrasil.EstaDentro(f.Latitude, f.Longitude, estadoInfo))
                .OrderByDescending(f => f.Intensidade)
                .ToList();

            ExibirFocos(estadoInfo, focos);
        }

        Console.WriteLine("Programa encerrado.");
    }

    private static void ListarEstados()
    {
        Console.WriteLine();
        Console.WriteLine("Estados disponiveis:");
        foreach (var s in EstadosBrasil.Todos.OrderBy(s => s.Nome))
            Console.WriteLine($"  {s.Nome,-22} {s.Sigla}");
        Console.WriteLine();
    }

    private static void ExibirFocos(InfoEstado estadoInfo, List<FocoIncendio> focos)
    {
        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"  Estado: {estadoInfo.Nome} ({estadoInfo.Sigla})");
        Console.WriteLine($"  Total de focos: {focos.Count}");

        if (focos.Count > 0)
        {
            var mediaInt = focos.Average(f => f.Intensidade);
            var maxInt = focos.Max(f => f.Intensidade);
            var alto = focos.Count(f => f.Risco == NivelRisco.Alto);
            var medio = focos.Count(f => f.Risco == NivelRisco.Medio);
            var baixo = focos.Count(f => f.Risco == NivelRisco.Baixo);

            Console.WriteLine($"  Intensidade media: {mediaInt:F1}K  |  Maxima: {maxInt:F1}K");
            Console.WriteLine($"  Risco: [ALTO {alto}]  [MEDIO {medio}]  [BAIXO {baixo}]");

            Console.WriteLine($"  Satelites: {string.Join(", ", focos.Select(f => f.Satelite.Nome).Distinct())}");
        }

        Console.WriteLine(new string('-', 60));

        if (focos.Count == 0)
        {
            Console.WriteLine("Nenhum foco de incendio encontrado para este estado.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"{"Intensidade",-12} {"Latitude",-10} {"Longitude",-10} {"Risco",-8} {"Satelite",-10} {"Detectado",-14}");
            Console.WriteLine(new string('-', 64));

            foreach (var f in focos.Take(50))
            {
                var risco = f.Risco switch
                {
                    NivelRisco.Alto => "ALTO",
                    NivelRisco.Medio => "MEDIO",
                    _ => "BAIXO"
                };
                Console.WriteLine($"{f.Intensidade,8:F1}K  {f.Latitude,8:F3}  {f.Longitude,8:F3}  {risco,-8} {f.Satelite.Nome,-10} {f.DetectadoEm:dd/MM HH:mm}");
            }

            if (focos.Count > 50)
                Console.WriteLine($"(Mostrando 50 de {focos.Count} focos)");
        }

        Console.WriteLine();
    }
}
