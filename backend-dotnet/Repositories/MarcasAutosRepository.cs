using backend_dotnet.Data;
using backend_dotnet.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend_dotnet.Repositories;

/// <summary>
/// Implementación del repositorio de solo lectura para <see cref="MarcaAuto"/>.
/// Centraliza las consultas a la base de datos y permite suplantar la fuente de datos en pruebas.
/// </summary>
public class MarcasAutosRepository : IMarcasAutosRepository
{
    private readonly AppDbContext _db;

    public MarcasAutosRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<MarcaAuto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.MarcasAutos
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
