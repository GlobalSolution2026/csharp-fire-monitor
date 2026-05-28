namespace FireMonitor;

public class ConfiguracaoNasa
{
    public const string Secao = "NasaSettings";
    public string ApiKey { get; set; } = "demo";
    public string BaseUrl { get; set; } = "https://firms.modaps.eosdis.nasa.gov/api/area/csv";
    public string Fonte { get; set; } = "VIIRS_SNPP_NRT";
    public string Area { get; set; } = "world";
    public int DiasAtras { get; set; } = 1;
    public string RotuloRegiao { get; set; } = "";
}
