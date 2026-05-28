namespace FireMonitor.Models;

public readonly struct CoordenadaGeografica
{
    public double Latitude { get; }
    public double Longitude { get; }

    public CoordenadaGeografica(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public override string ToString() => $"{Latitude:F3}, {Longitude:F3}";
}
