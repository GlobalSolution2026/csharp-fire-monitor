namespace FireMonitor.Services;

public record InfoEstado(string Nome, string Sigla, double Oeste, double Sul, double Leste, double Norte);

public static class EstadosBrasil
{
    public static readonly List<InfoEstado> Todos =
    [
        new("Acre", "AC", -73.5, -11.5, -66.5, -7.0),
        new("Alagoas", "AL", -37.5, -10.5, -35.0, -8.5),
        new("Amapa", "AP", -53.0, 1.0, -50.0, 4.5),
        new("Amazonas", "AM", -73.0, -10.0, -56.0, 2.0),
        new("Bahia", "BA", -46.5, -18.5, -37.0, -8.5),
        new("Ceara", "CE", -41.5, -8.0, -37.0, -2.5),
        new("Distrito Federal", "DF", -48.5, -16.5, -47.0, -15.0),
        new("Espirito Santo", "ES", -42.0, -21.5, -39.5, -17.5),
        new("Goias", "GO", -53.0, -19.5, -46.0, -12.5),
        new("Maranhao", "MA", -48.0, -11.0, -41.0, -1.0),
        new("Mato Grosso", "MT", -62.0, -18.0, -50.0, -7.0),
        new("Mato Grosso do Sul", "MS", -58.0, -24.0, -51.0, -17.0),
        new("Minas Gerais", "MG", -51.0, -23.0, -39.5, -14.0),
        new("Para", "PA", -56.0, -10.0, -46.0, 1.0),
        new("Paraiba", "PB", -38.5, -8.5, -34.5, -6.5),
        new("Parana", "PR", -54.5, -27.0, -48.0, -22.5),
        new("Pernambuco", "PE", -42.0, -9.5, -34.5, -7.0),
        new("Piaui", "PI", -46.0, -11.0, -40.5, -2.5),
        new("Rio de Janeiro", "RJ", -45.0, -23.5, -40.5, -20.5),
        new("Rio Grande do Norte", "RN", -38.0, -7.0, -34.5, -4.5),
        new("Rio Grande do Sul", "RS", -57.5, -34.0, -49.5, -27.0),
        new("Rondonia", "RO", -66.0, -14.0, -59.5, -7.5),
        new("Roraima", "RR", -65.0, 0.0, -59.0, 5.5),
        new("Santa Catarina", "SC", -53.5, -29.5, -48.5, -25.5),
        new("Sao Paulo", "SP", -53.0, -25.5, -44.0, -19.5),
        new("Sergipe", "SE", -38.0, -11.5, -36.5, -9.5),
        new("Tocantins", "TO", -50.5, -13.5, -46.0, -5.0)
    ];

    public static string? GetNomePorSigla(string sigla) =>
        Todos.FirstOrDefault(s => s.Sigla.Equals(sigla, StringComparison.OrdinalIgnoreCase))?.Nome;

    public static bool EstaDentro(double lat, double lon, InfoEstado estado) =>
        lat >= estado.Sul && lat <= estado.Norte &&
        lon >= estado.Oeste && lon <= estado.Leste;

    public static string? LocalizarEstado(double lat, double lon)
    {
        foreach (var s in Todos)
            if (EstaDentro(lat, lon, s))
                return s.Nome;
        return null;
    }

    public static string GetBoundingBox(string sigla)
    {
        var s = Todos.FirstOrDefault(x => x.Sigla.Equals(sigla, StringComparison.OrdinalIgnoreCase));
        if (s is null) return "world";
        return $"{s.Oeste},{s.Sul},{s.Leste},{s.Norte}";
    }
}
