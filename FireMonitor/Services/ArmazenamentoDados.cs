using System.Text.Json;
using FireMonitor.Models;

namespace FireMonitor.Services;

public class ArmazenamentoDados
{
    private readonly string _caminhoArquivo;
    private int _proximoId;

    public ArmazenamentoDados(string caminhoArquivo = "focos.json")
    {
        _caminhoArquivo = caminhoArquivo;
    }

    public async Task<List<FocoIncendio>> CarregarTodosAsync()
    {
        if (!File.Exists(_caminhoArquivo))
            return [];

        var json = await File.ReadAllTextAsync(_caminhoArquivo);
        var focos = JsonSerializer.Deserialize<List<FocoIncendio>>(json) ?? [];
        _proximoId = focos.Count > 0 ? focos.Max(f => f.Id) + 1 : 1;
        return focos;
    }

    public async Task<int> AdicionarNovosAsync(List<FocoIncendio> novosFocos)
    {
        var existentes = await CarregarTodosAsync();

        var chaves = new HashSet<(double Lat, double Lon, DateTime DetectadoEm, string Sat)>(
            existentes.Select(f => (Math.Round(f.Latitude, 3), Math.Round(f.Longitude, 3), f.DetectadoEm, f.NomeSatelite)));

        var unicos = new List<FocoIncendio>();
        foreach (var foco in novosFocos)
        {
            var chave = (Math.Round(foco.Latitude, 3), Math.Round(foco.Longitude, 3), foco.DetectadoEm, foco.NomeSatelite);
            if (!chaves.Contains(chave))
            {
                foco.Id = _proximoId++;
                unicos.Add(foco);
                chaves.Add(chave);
            }
        }

        if (unicos.Count == 0)
            return 0;

        existentes.AddRange(unicos);
        await SalvarTodosAsync(existentes);
        return unicos.Count;
    }

    private async Task SalvarTodosAsync(List<FocoIncendio> focos)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(focos, options);
        await File.WriteAllTextAsync(_caminhoArquivo, json);
    }
}
