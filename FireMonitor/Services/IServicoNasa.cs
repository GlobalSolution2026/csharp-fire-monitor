using FireMonitor.Models;

namespace FireMonitor.Services;

public interface IServicoNasa
{
    Task<List<FocoIncendio>> BuscarDadosAsync();
}
