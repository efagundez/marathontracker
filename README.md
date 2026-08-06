# MarathonTracker Pro (Ecosistema .NET 8: ASP.NET Core + .NET MAUI)

Solución monorepo de alto rendimiento para el seguimiento en tiempo real de maratones con soporte para alta concurrencia, geolocalización precisa y rankings en vivo en C#.

## Arquitectura del Proyecto (C# / .NET 8)

- **`backend/MarathonTracker.API`**: API REST y WebSockets/SignalR construida con ASP.NET Core 8 Web API, PostgreSQL (Entity Framework Core) para almacenamiento persistente ("Single Source of Truth") y Redis 7 (StackExchange.Redis) para datos de alta velocidad ("Hot Data").
- **`frontend-maui/MarathonTracker.MAUI`**: Aplicación multiplataforma en .NET MAUI (Android, iOS, Windows, macOS) construida en C# y XAML con el patrón MVVM.
- **`shared/MarathonTracker.Contracts`**: Biblioteca de clases C# compartida entre el Backend y la app móvil (DTOs y Enums).
- **`docker-compose.yml`**: Configuración de servicios de infraestructura (PostgreSQL 15 + Redis 7 Alpine).

## Estructura de Datos en Tiempo Real (Redis)

1. **Ubicaciones en vivo (GeoSpatial)**:
   - `GEOADD race:live_positions <lon> <lat> <runner_id>`
2. **Tabla de Líderes (Sorted Sets)**:
   - `ZADD race:leaderboard:<category> <timestamp_score> <runner_id>`
3. **Caché del Corredor (JSON Cache)**:
   - `runner:detail:<id>`

## Instrucciones de Inicio

### 1. Levantar Infraestructura (PostgreSQL + Redis)
```powershell
docker-compose up -d
```

### 2. Iniciar Backend (ASP.NET Core Web API)
```powershell
cd backend/MarathonTracker.API
dotnet run
```
El servidor backend escuchará en `http://localhost:5000` con Swagger UI en `http://localhost:5000/swagger`.

### 3. Ejecutar Cliente Multiplataforma (.NET MAUI)
Abrir la solución `MarathonTracker.sln` en **Visual Studio 2022** o **Visual Studio Code** (con extensión .NET MAUI) y seleccionar el destino deseado (Android Emulator, Windows Machine o iOS Simulator).
