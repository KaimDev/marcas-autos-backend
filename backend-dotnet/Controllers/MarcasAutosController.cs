using backend_dotnet.Entities;
using backend_dotnet.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace backend_dotnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarcasAutosController : ControllerBase
{
    private readonly IMarcasAutosRepository _repo;

    public MarcasAutosController(IMarcasAutosRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Obtiene todas las marcas de autos.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MarcaAuto>>> Get()
    {
        var marcas = await _repo.GetAllAsync();
        return Ok(marcas);
    }
}