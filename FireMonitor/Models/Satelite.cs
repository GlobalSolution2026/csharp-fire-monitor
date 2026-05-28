namespace FireMonitor.Models;

public abstract class Satelite
{
    public string Nome { get; init; }
    public string Abreviacao { get; init; }
    public string Orbita { get; init; }

    protected Satelite(string nome, string abreviacao, string orbita)
    {
        Nome = nome;
        Abreviacao = abreviacao;
        Orbita = orbita;
    }

    public abstract string GetInfoOrbita();

    public override string ToString() => Nome;
}

public sealed class ViirsSNPP : Satelite
{
    public ViirsSNPP() : base("VIIRS S-NPP", "SNPP", "Polar") { }
    public override string GetInfoOrbita() => "824km altitude, varredura 3060km, 2 passagens/dia";
}

public sealed class NOAA20 : Satelite
{
    public NOAA20() : base("NOAA-20", "NOAA20", "Polar") { }
    public override string GetInfoOrbita() => "824km altitude, varredura 3060km, 2 passagens/dia";
}

public sealed class Modis : Satelite
{
    public Modis() : base("MODIS", "MOD", "Polar") { }
    public override string GetInfoOrbita() => "705km altitude, varredura 2330km, 2 passagens/dia";
}

public static class FabricaSatelite
{
    public static Satelite Criar(string? nome)
    {
        return (nome ?? "").ToLowerInvariant() switch
        {
            "npp" or "viirs" => new ViirsSNPP(),
            "noaa-20" or "noaa20" => new NOAA20(),
            "modis" or "terra" or "aqua" => new Modis(),
            _ => new ViirsSNPP()
        };
    }
}
