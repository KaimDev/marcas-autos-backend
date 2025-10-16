using System;
using System.Linq;
using System.Threading.Tasks;
using backend_dotnet.Data;
using backend_dotnet.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend_dotnet.Tests;

public class MigrationsTests
{
    private static (AppDbContext Ctx, SqliteConnection Conn) CreateMigratedSqliteContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning))
            .Options;

        var ctx = new AppDbContext(options);
        ctx.Database.Migrate();
        return (ctx, connection);
    }

    /// <summary>
    /// Verifica que las migraciones se aplican correctamente y que los datos semilla (seed) fueron insertados.
    /// Esta prueba crea una base de datos en memoria, aplica las migraciones y comprueba que existan
    /// tres entradas en la tabla de marcas con los nombres esperados: Toyota, Ford y Volkswagen.
    /// </summary>
    [Fact]
    public async Task ApplyingMigrations_CreatesSchema_And_SeedsData()
    {
        var (ctx, conn) = CreateMigratedSqliteContext();
        await using var usingCtx = ctx;
        await using var usingConn = conn;

        var marcas = await ctx.MarcasAutos.OrderBy(m => m.Id).ToListAsync();
        Assert.Equal(3, marcas.Count);
        Assert.Collection(marcas,
            m => Assert.Equal("Toyota", m.Nombre),
            m => Assert.Equal("Ford", m.Nombre),
            m => Assert.Equal("Volkswagen", m.Nombre));
    }

    /// <summary>
    /// Verifica que la propiedad "Nombre" en la entidad MarcaAuto es obligatoria según el esquema de la base de datos.
    /// Se espera que al intentar guardar una entidad con "Nombre" nulo se produzca una excepción de actualización de EF Core.
    /// </summary>
    /// <returns>Asegura que se lance una DbUpdateException cuando se intente persistir una MarcaAuto con "Nombre" nulo.</returns>
    [Fact]
    public async Task Nombre_Is_Required_By_Schema()
    {
        var (ctx, conn) = CreateMigratedSqliteContext();
        await using var usingCtx = ctx;
        await using var usingConn = conn;

        ctx.MarcasAutos.Add(new MarcaAuto { Nombre = null! });
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            await ctx.SaveChangesAsync();
        });
    }
}
