# Backend .NET (C#) — API de Marcas de Autos

Este proyecto es una API REST construida con .NET 9 y Entity Framework Core que expone un endpoint para obtener marcas de autos desde una base de datos PostgreSQL. Incluye patrón Repository para acceso a datos, migraciones con seed inicial y un entorno de ejecución con Docker Compose (API + PostgreSQL).

## Índice
- Requisitos
- Ejecución rápida con Docker Compose
- Arquitectura del proyecto
  - Capas lógicas (Controllers, Repositories, Data/EF Core, Entities)
  - Arquitectura de despliegue (Docker Compose)
- Endpoints
- Desarrollo local sin Docker (opcional)
- Pruebas unitarias
- Solución de problemas (FAQ)
- Estructura del repositorio

---

## Requisitos
- Docker Desktop (o Docker Engine) y Docker Compose v2.
- Puertos disponibles: 8080 (API) y 5432 (PostgreSQL).

## Ejecución rápida con Docker Compose
Desde la carpeta raíz del repositorio:

```
# Construye imágenes y levanta servicios en primer plano
docker compose up --build

# (Opcional) Ejecutar en segundo plano
# docker compose up -d --build
```

Una vez que ambos servicios estén arriba:

- API: http://localhost:8080/api/marcasautos
- La API aplica migraciones en el arranque y carga datos seed (Toyota, Ford, Volkswagen).

Para apagar y limpiar volúmenes de datos (reiniciar DB):
```
docker compose down -v
```

### Variables y puertos relevantes
El archivo `docker-compose.yml` define:
- Servicio `db` (PostgreSQL 16):
  - Variables: `POSTGRES_USER=postgres`, `POSTGRES_PASSWORD=postgres`, `POSTGRES_DB=backenddb`
  - Puerto: `5432:5432`
  - Volumen persistente: `pgdata`
  - Healthcheck: espera a que la DB esté lista
- Servicio `api` (construido desde `backend-dotnet/Dockerfile`):
  - Variables: 
    - `ASPNETCORE_URLS=http://+:8080` (expone Kestrel)
    - `POSTGRES_CONNECTION=Host=db;Port=5432;Database=backenddb;Username=postgres;Password=postgres`
  - Puerto: `8080:8080`
  - `depends_on` con condición de salud de la DB

Notas:
- El proyecto obtiene la cadena de conexión en este orden: `ConnectionStrings:Postgres` (appsettings) > `POSTGRES_CONNECTION` (env var) > variables estilo Azure > valor por defecto local.
- En producción, la API arranca con `ASPNETCORE_ENVIRONMENT=Production` por defecto. El OpenAPI JSON solo se habilita en Development (ver más abajo cómo habilitarlo).

---

## Arquitectura del proyecto

### Capas lógicas
- Controllers (capa Web API):
  - `MarcasAutosController` expone `GET /api/marcasautos`.
- Repositories (patrón Repository):
  - Interfaz `IMarcasAutosRepository` (solo lectura) y su implementación `MarcasAutosRepository`.
  - Encapsula consultas EF Core con `AsNoTracking` y orden determinista por Id.
- Data (acceso a datos con EF Core):
  - `AppDbContext` (DbContext) configura la entidad `MarcaAuto` y aplica seed.
  - Migraciones (`Migrations/*`) crean la tabla `MarcasAutos` e insertan 3 filas iniciales.
  - En el arranque, la aplicación intenta `Database.Migrate()` y, si algo falla, usa `EnsureCreated()` como fallback (útil en entornos de desarrollo/tests).
- Entities (modelo de dominio):
  - `MarcaAuto { Id, Nombre }` mapeada a la tabla `MarcasAutos`.

Flujo de datos (lectura):
Cliente → Controller → Repository → EF Core (DbContext) → PostgreSQL → respuesta JSON

### Arquitectura de despliegue (Docker Compose)
- Servicio `db` (PostgreSQL): base de datos persistida en volumen `pgdata` y con healthcheck.
- Servicio `api`: imagen construida desde el repo con el `Dockerfile`, expone el puerto 8080 y consume la DB mediante el hostname `db` (red interna de Docker).
- Inicialización: `api` espera a que `db` esté saludable; al arrancar, aplica migraciones y seed.

Opcional: habilitar OpenAPI (solo Development) en contenedor añadiendo la variable de entorno:
```yaml
services:
  api:
    environment:
      ASPNETCORE_ENVIRONMENT: Development
```
Luego podrás consultar el documento en:
- http://localhost:8080/openapi/v1.json

---

## Endpoints
- GET `/api/marcasautos`
  - Respuesta 200 OK (JSON):
    ```json
    [
      { "id": 1, "nombre": "Toyota" },
      { "id": 2, "nombre": "Ford" },
      { "id": 3, "nombre": "Volkswagen" }
    ]
    ```

Ejemplos de prueba rápida:
- cURL: `curl http://localhost:8080/api/marcasautos`
- PowerShell: `iwr http://localhost:8080/api/marcasautos | Select-Object -ExpandProperty Content`

---

## Desarrollo local sin Docker (opcional)
1) Asegúrate de tener PostgreSQL corriendo localmente y la cadena de conexión en `backend-dotnet/appsettings.Development.json` correcta.
2) Desde la carpeta `backend-dotnet/` (proyecto Web):
```
dotnet run
```
3) Consumir: `http://localhost:<puerto>/api/marcasautos` (el puerto se muestra en consola).

Nota: La aplicación ejecuta migraciones al inicio; no necesitas aplicar `dotnet ef database update` manualmente para correr.

---

## Pruebas unitarias
Ejecuta todas las pruebas (xUnit) desde la raíz del repo:
```
dotnet test backend-dotnet.sln
```
El proyecto de pruebas usa EF Core InMemory y valida que el endpoint devuelve las 3 marcas seed.


## Estructura del repositorio
- `backend-dotnet/` — Proyecto Web API (C#/.NET 9)
  - `Controllers/` — Controladores HTTP
  - `Repositories/` — Interfaces e implementaciones del patrón Repository
  - `Data/` — DbContext y configuración EF Core
  - `Entities/` — Entidades del dominio
  - `Migrations/` — Migraciones EF Core y snapshot del modelo
  - `appsettings*.json` — Configuración (cadenas de conexión, logs)
  - `Dockerfile` — Imagen de la API
- `backend-dotnet.Tests/` — Pruebas unitarias con xUnit
- `docker-compose.yml` — Orquestación de `api` + `db`
- `backend-dotnet.sln` — Solución .NET

---
