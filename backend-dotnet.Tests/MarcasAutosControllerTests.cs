using backend_dotnet.Controllers;
using backend_dotnet.Data;
using backend_dotnet.Entities;
using backend_dotnet.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace backend_dotnet.Tests;

public class MarcasAutosControllerTests
{
    /// <summary>
    /// Crea un contexto de base de datos en memoria con datos semilla.
    /// </summary>
    /// <param name="dbName"></param>
    /// <returns></returns>
    private static AppDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var ctx = new AppDbContext(options);
        
        ctx.Database.EnsureDeleted();
        ctx.Database.EnsureCreated();

        if (!ctx.MarcasAutos.Any())
        {
            ctx.MarcasAutos.AddRange(new[]
            {
                new MarcaAuto { Id = 1, Nombre = "Toyota" },
                new MarcaAuto { Id = 2, Nombre = "Ford" },
                new MarcaAuto { Id = 3, Nombre = "Volkswagen" }
            });
            ctx.SaveChanges();
        }
        return ctx;
    }

    /// <summary>
    /// Verifica que el endpoint Get del controlador devuelve todas las marcas semilla
    /// envueltas en un OkObjectResult, y que los valores coinciden con los datos semilla.
    /// </summary>
    [Fact]
    public async Task Get_Returns_All_Seeded_Marcas()
    {
        // Arrange
        await using var ctx = CreateInMemoryContext(nameof(Get_Returns_All_Seeded_Marcas));
        var repo = new MarcasAutosRepository(ctx);
        var controller = new MarcasAutosController(repo);

        // Act
        var result = await controller.Get();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(ok.Value);
        Assert.Equal(3, marcas.Count());
        Assert.Collection(marcas.OrderBy(m => m.Id),
            m => Assert.Equal("Toyota", m.Nombre),
            m => Assert.Equal("Ford", m.Nombre),
            m => Assert.Equal("Volkswagen", m.Nombre));
    }
}
