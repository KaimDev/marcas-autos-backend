using backend_dotnet.Entities;

namespace backend_dotnet.Repositories;

/// <summary>
/// Contrato de repositorio para consultas relacionadas con <see cref="MarcaAuto"/>.
/// Aplica el patrón Repository para desacoplar el acceso a datos de la capa Web.
/// Solo expone operaciones de lectura solicitadas en el enunciado.
/// </summary>
public interface IMarcasAutosRepository
{
    /// <summary>
    /// Obtiene todas las marcas de autos, ordenadas por Id.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Secuencia de marcas.</returns>
    Task<IEnumerable<MarcaAuto>> GetAllAsync(CancellationToken cancellationToken = default);
}
