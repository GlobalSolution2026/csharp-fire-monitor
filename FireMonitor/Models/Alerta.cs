namespace FireMonitor.Models;

public abstract class Alerta
{
    public DateTime CriadoEm { get; init; } = DateTime.UtcNow;
    public double Intensidade { get; }

    protected Alerta(double intensidade)
    {
        Intensidade = intensidade;
    }

    public abstract string GetMensagem();
    public abstract ConsoleColor GetCorDisplay();
}

public class AlertaIncendio : Alerta
{
    public AlertaIncendio(double intensidade) : base(intensidade) { }

    public override string GetMensagem() =>
        $"Foco de incendio detectado - Intensidade: {Intensidade:F1}K";

    public override ConsoleColor GetCorDisplay() => ConsoleColor.Yellow;
}

public sealed class AlertaCritico : AlertaIncendio
{
    public AlertaCritico(double intensidade) : base(intensidade) { }

    public override string GetMensagem() =>
        $"!! ALERTA CRITICO !! Foco com intensidade elevada: {Intensidade:F1}K";

    public override ConsoleColor GetCorDisplay() => ConsoleColor.Red;
}

public static class FabricaAlerta
{
    public static Alerta Criar(double intensidade) =>
        intensidade > 330 ? new AlertaCritico(intensidade) : new AlertaIncendio(intensidade);
}
