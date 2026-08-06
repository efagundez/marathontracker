# MarathonTracker Pro (Sistema de Seguimiento de Eventos Deportivos)

Solución monorepo escalable para el seguimiento en tiempo real de maratones con soporte para alta concurrencia, geolocalización precisa y rankings en vivo.

## Arquitectura del Proyecto (Monorepo)

- **`backend/`**: API REST y WebSockets construida con NestJS, PostgreSQL (TypeORM) para almacenamiento persistente ("Single Source of Truth") y Redis 7 para datos de alta velocidad ("Hot Data").
- **`frontend-android/`**: Aplicación nativa en Kotlin (Jetpack Compose / Gradle).
- **`frontend-ios/`**: Aplicación nativa en Swift (SwiftUI).
- **`shared/`**: Interfaces y contratos TypeScript compartidos.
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
```bash
docker-compose up -d
```

### 2. Iniciar Backend (NestJS)
```bash
cd backend
npm install
npm run start:dev
```
El servidor backend escuchará en `http://localhost:3000`.

### 3. Cliente Android
Abrir la carpeta `frontend-android` en Android Studio.

### 4. Cliente iOS
Abrir la carpeta `frontend-ios` en Xcode.
