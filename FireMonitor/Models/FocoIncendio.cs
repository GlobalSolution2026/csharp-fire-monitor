using System.Text.Json.Serialization;

namespace FireMonitor.Models;

public class FocoIncendio
{
    public int Id { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Intensidade { get; set; }
    public int Confianca { get; set; }
    public string NomeSatelite { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public DateTime DetectadoEm { get; set; }
    public NivelRisco Risco { get; set; }

    [JsonIgnore]
    public CoordenadaGeografica Coordenadas => new(Latitude, Longitude);

    [JsonIgnore]
    public Satelite Satelite => FabricaSatelite.Criar(NomeSatelite);

    [JsonIgnore]
    public Alerta Alerta => FabricaAlerta.Criar(Intensidade);

    public FocoIncendio() { }

    public FocoIncendio(double latitude, double longitude, double intensidade,
                        string nomeSatelite, DateTime detectadoEm)
    {
        Latitude = latitude;
        Longitude = longitude;
        Intensidade = intensidade;
        NomeSatelite = nomeSatelite;
        DetectadoEm = detectadoEm;
        Risco = ClassificarRisco(intensidade);
    }

    public double GetIntensidadeEmCelsius() =>
        Math.Round(Intensidade - 273.15, 1);

    private static NivelRisco ClassificarRisco(double intensidade)
    {
        if (intensidade > 330) return NivelRisco.Alto;
        if (intensidade > 300) return NivelRisco.Medio;
        return NivelRisco.Baixo;
    }
}
