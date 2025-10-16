using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend_dotnet.Data;
using backend_dotnet.Entities;
using backend_dotnet.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend_dotnet.Tests;

public class MarcasAutosRepositoryTests
{
    private static AppDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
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
    /// Crea un contexto SQLite en memoria para fines de prueba. El método inicializa
    /// una conexión SQLite, configura el DbContext con esta conexión y garantiza
    /// que el esquema de la base de datos se crea sin migraciones.
    /// </summary>
    /// <returns>
    /// Una tupla que contiene una instancia de <see cref="AppDbContext"/> y la conexión SQLite.
    /// El contexto está configurado para usar una base de datos SQLite en memoria, y la conexión se
    /// puede usar para gestionar el ciclo de vida de la base de datos.
    /// </returns>
    private static (AppDbContext Ctx, SqliteConnection Conn) CreateSqliteContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var ctx = new AppDbContext(options);
        // Create schema without migrations for this specific repo test; relies on model seeding if any
        ctx.Database.EnsureCreated();

        return (ctx, connection);
    }

    /// <summary>
    /// Verifica que <see cref="MarcasAutosRepository.GetAllAsync"/> devuelve todas las marcas
    /// en orden esperado y que la consulta se realiza sin seguimiento de cambios (AsNoTracking).
    /// </summary>
    [Fact]
    public async Task GetAllAsync_Returns_All_Ordered_And_NotTracked()
    {
        await using var ctx = CreateInMemoryContext(nameof(GetAllAsync_Returns_All_Ordered_And_NotTracked));
        var repo = new MarcasAutosRepository(ctx);

        var result = await repo.GetAllAsync(CancellationToken.None);

        Assert.Equal(3, result.Count());
        Assert.Collection(result.ToList(),
            m => Assert.Equal("Toyota", m.Nombre),
            m => Assert.Equal("Ford", m.Nombre),
            m => Assert.Equal("Volkswagen", m.Nombre));

        // Ensure AsNoTracking is applied (no entries tracked in ChangeTracker)
        Assert.False(ctx.ChangeTracker.Entries().Any());
    }

    /// <summary>
    /// Verifica que <see cref="MarcasAutosRepository.GetAllAsync"/> lanza una
    /// <see cref="OperationCanceledException"/> si el token de cancelación ya está cancelado.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_Throws_OperationCanceled_When_Token_PreCanceled()
    {
        var (ctx, conn) = CreateSqliteContext();
        await using var usingCtx = ctx;
        await using var usingConn = conn;
        var repo = new MarcasAutosRepository(ctx);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await repo.GetAllAsync(cts.Token);
        });
    }
}
