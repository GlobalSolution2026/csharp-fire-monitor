using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FireMonitor.Models;
using Microsoft.Extensions.Options;

namespace FireMonitor.Services;

public class ServicoNasa : IServicoNasa
{
    private readonly HttpClient _httpClient;
    private readonly ConfiguracaoNasa _config;

    public ServicoNasa(HttpClient httpClient, IOptions<ConfiguracaoNasa> config)
    {
        _httpClient = httpClient;
        _config = config.Value;
    }

    public async Task<List<FocoIncendio>> BuscarDadosAsync()
    {
        try
        {
            return await BuscarDaApiAsync();
        }
        catch (Exception)
        {
            if (_config.ApiKey == "demo")
                return CarregarFallback();
            throw;
        }
    }

    private async Task<List<FocoIncendio>> BuscarDaApiAsync()
    {
        var url = $"{_config.BaseUrl}/{_config.ApiKey}/{_config.Fonte}/{_config.Area}/{_config.DiasAtras}";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            var snippet = errorBody.Length > 300 ? errorBody[..300] : errorBody;
            throw new HttpRequestException($"API retornou {(int)response.StatusCode}. Detalhes: {snippet}");
        }

        var contentType = response.Content.Headers.ContentType?.MediaType ?? "";
        var body = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(body))
            return [];

        if (contentType.Contains("json", StringComparison.OrdinalIgnoreCase))
            return ParseJson(body);

        return ParseCsv(body);
    }

    private static List<FocoIncendio> ParseJson(string json)
    {
        if (json.Trim() is "[]" or "")
            return [];

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        try
        {
            var raw = JsonSerializer.Deserialize<List<JsonFocoDto>>(json, options);
            return raw?.Select(Mapear).ToList() ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private List<FocoIncendio> ParseCsv(string csv)
    {
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (lines.Length < 2) return [];

        var headers = lines[0].Trim().Split(',', StringSplitOptions.TrimEntries);
        var colMap = MapearColunas(headers);

        if (colMap.Lat is null || colMap.Lon is null || colMap.Intensidade is null)
            return [];

        var focos = new List<FocoIncendio>();
        for (int i = 1; i < lines.Length; i++)
        {
            var row = lines[i].Trim();
            if (string.IsNullOrEmpty(row)) continue;

            var cols = SplitCsvLine(row);
            if (cols.Count <= Math.Max(colMap.Lat.Value, Math.Max(colMap.Lon.Value, colMap.Intensidade.Value)))
                continue;

            try
            {
                var lat = double.Parse(cols[colMap.Lat.Value], CultureInfo.InvariantCulture);
                var lon = double.Parse(cols[colMap.Lon.Value], CultureInfo.InvariantCulture);
                var intensidade = double.Parse(cols[colMap.Intensidade.Value], CultureInfo.InvariantCulture);
                var satelite = colMap.Sat is not null && colMap.Sat < cols.Count ? cols[colMap.Sat.Value] : "";
                var detectadoEm = ParseDateTime(
                    colMap.Data is not null && colMap.Data < cols.Count ? cols[colMap.Data.Value] : null,
                    colMap.Hora is not null && colMap.Hora < cols.Count && int.TryParse(cols[colMap.Hora.Value], out var t) ? t : 0);

                focos.Add(new FocoIncendio(lat, lon, intensidade, satelite, detectadoEm));
            }
            catch (Exception) { }
        }

        return focos;
    }

    private static FocoIncendio Mapear(JsonFocoDto dto)
    {
        var detectadoEm = ParseDateTime(dto.DataAquisicao, dto.HoraAquisicao);
        return new FocoIncendio(dto.Latitude, dto.Longitude, dto.Intensidade, dto.Satelite ?? "", detectadoEm);
    }

    private static DateTime ParseDateTime(string? dataStr, int horaInt)
    {
        var timeStr = horaInt.ToString("D4");
        var hora = timeStr.Length >= 2 ? int.Parse(timeStr[..2]) : 0;
        var minuto = timeStr.Length >= 4 ? int.Parse(timeStr[2..4]) : 0;

        if (DateTime.TryParse(dataStr, out var data))
            return data.AddHours(hora).AddMinutes(minuto).ToUniversalTime();

        return DateTime.UtcNow;
    }

    private static (int? Lat, int? Lon, int? Intensidade, int? Data, int? Hora, int? Sat) MapearColunas(string[] headers)
    {
        int? lat = null, lon = null, intensidade = null, data = null, hora = null, sat = null;

        for (int i = 0; i < headers.Length; i++)
        {
            var h = headers[i].Trim().ToLowerInvariant();
            if (h == "latitude") lat = i;
            else if (h == "longitude") lon = i;
            else if (h is "bright_ti4" or "brightness") intensidade = i;
            else if (h == "acq_date") data = i;
            else if (h == "acq_time") hora = i;
            else if (h == "satellite") sat = i;
        }

        return (lat, lon, intensidade, data, hora, sat);
    }

    private static List<string> SplitCsvLine(string line)
    {
        var cols = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"') inQuotes = !inQuotes;
            else if (c == ',' && !inQuotes)
            {
                cols.Add(current.ToString().Trim());
                current.Clear();
            }
            else current.Append(c);
        }

        cols.Add(current.ToString().Trim());
        return cols;
    }

    private List<FocoIncendio> CarregarFallback()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "example-response.json");
        if (!File.Exists(path)) return [];

        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var raw = JsonSerializer.Deserialize<List<JsonFocoDto>>(json, options);
        return raw?.Select(Mapear).ToList() ?? [];
    }

    private class JsonFocoDto
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        [JsonPropertyName("bright_ti4")]
        public double Intensidade { get; set; }
        [JsonPropertyName("satellite")]
        public string? Satelite { get; set; }
        [JsonPropertyName("acq_date")]
        public string? DataAquisicao { get; set; }
        [JsonPropertyName("acq_time")]
        public int HoraAquisicao { get; set; }
        [JsonPropertyName("confidence")]
        public string? Confianca { get; set; }
    }
}
