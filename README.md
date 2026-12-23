# HoloRed – API de datos con Redis, Cassandra y Neo4j

API REST en **C# / .NET 9** desarrollada para el módulo de **Acceso a Datos** del ciclo de Desarrollo de Aplicaciones Multiplataforma (DAM).

Simula el centro de mando de una flota espacial y usa **tres bases de datos NoSQL distintas**, cada una para el tipo de dato en el que mejor encaja:

| Base de datos | Uso en el proyecto | Por qué |
|---|---|---|
| **Redis** | Radar de naves y atraques en bahías | Datos temporales y muy rápidos, con caducidad automática (TTL) |
| **Cassandra** | Telemetría de impactos de combate | Gran volumen de escrituras e historial por sector y fecha |
| **Neo4j** | Inteligencia: espías y facciones | Relaciones complejas que se consultan como un grafo |

## Arquitectura

Solución organizada en capas:

```
HoloRed/                 → API: controladores, middleware y arranque (Program.cs)
HoloRed.Application/     → Interfaces de los servicios
HoloRed.Domain/          → Modelos del dominio
HoloRed.Infrastructure/  → Implementación con Redis, Cassandra y Neo4j,
                           migraciones y seeders
```

Incluye además:
- **Migraciones** propias para Cassandra y Neo4j, que se aplican al arrancar.
- **Seeders** con datos de ejemplo para las tres bases de datos.
- **Middleware** de gestión de errores y de autenticación por cabecera `X-Api-Key`.

## Endpoints

| Método | Ruta | Base de datos |
|---|---|---|
| PUT | `/api/v1/radar/baliza/{codigoNave}` | Redis |
| GET | `/api/v1/radar/baliza/{codigoNave}` | Redis |
| POST | `/api/v1/flota/atraque` | Redis |
| DELETE | `/api/v1/flota/atraque/{crucero}/{numeroBahia}` | Redis |
| POST | `/api/v1/telemetria/impacto` | Cassandra |
| GET | `/api/v1/telemetria/historial/{sectorId}` | Cassandra |
| GET | `/api/v1/inteligencia/{faccion}/traidores` | Neo4j |

## Puesta en marcha

Requisitos: **.NET 9 SDK** y **Docker**.

1. Levanta las tres bases de datos (desde la carpeta `HoloRed/`):
   ```bash
   docker compose up -d
   ```
2. Carga los datos de ejemplo (aplica migraciones y seeders):
   ```bash
   dotnet run --project HoloRed -- seed
   ```
3. Arranca la API:
   ```bash
   dotnet run --project HoloRed
   ```

> Las contraseñas de `docker-compose.yml` y `appsettings.json` son solo para los contenedores locales de desarrollo.

## Autor

**Daniel Fiz Almansa** – Estudiante de DAM en el IES Maestre de Calatrava (Ciudad Real)
[LinkedIn](https://www.linkedin.com/in/daniel-fiz-almansa-431397254/) · [GitHub](https://github.com/danielfizalmansa)
