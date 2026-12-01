# Gestión de Clientes y Asesores de Ventas

Prueba técnica — Desarrollador/a .NET Full Stack (C#).

API REST en **ASP.NET Core 8 (C#)** + **Entity Framework Core** sobre **SQL Server**
(base de datos `Test`), con un frontend web simple (HTML/Bootstrap/JS) servido por
el mismo proyecto, que consume esa API.

## Qué resuelve

- CRUD de **Clientes** (Código único, Nombre, Dirección, Teléfono, Email).
- CRUD de **Asesores de Ventas** (Código único, Nombre, Nivel, Jefe inmediato).
  - Nivel 1 = Jefe de Grupo, Nivel 2 = Asesor normal.
  - El jefe inmediato de un asesor siempre debe ser un asesor **Nivel 1**
    (validado en el backend, no solo en el formulario).
- Vínculo de uno o varios Clientes a un Asesor de Ventas (`Cliente.AsesorId`).
- Formulario de **consulta jerárquica**: se selecciona un asesor y se listan sus
  clientes; si el seleccionado es un Jefe de Grupo (Nivel 1), se listan los
  clientes de todos los asesores a su cargo.

## Arquitectura

```
GestionVentasApp/
├── Models/        # Entidades EF Core (Cliente, Asesor, NivelAsesor)
├── Data/          # TestDbContext + datos de ejemplo (DbSeeder)
├── DTO/           # Contratos de entrada/salida del API (ApiResponse<T>, ...)
├── Services/      # Reglas de negocio (validaciones, consulta jerárquica)
├── Controllers/   # Controladores API ([ApiController], JSON)
├── Migrations/    # Migraciones de EF Core (Code First)
└── wwwroot/       # Frontend estático que consume la API (index.html + app.js)
```

Capas separadas (Controller → Service → DbContext) para que la lógica de
negocio (p. ej. "el jefe debe ser Nivel 1") no dependa de EF Core ni de HTTP, y
sea fácil de probar o reemplazar.

## Cómo ejecutarlo

### Opción A — Visual Studio / `dotnet run` (sin Docker)

Requiere **SQL Server LocalDB** (incluido con Visual Studio / SQL Server
Express). La cadena de conexión por defecto en `appsettings.json` ya apunta a
`(localdb)\mssqllocaldb`, base de datos `Test`.

1. Abrir `GestionVentasApp.csproj` en Visual Studio y presionar **F5**
   (o `dotnet run` desde esta carpeta).
2. Al iniciar, el proyecto aplica las migraciones automáticamente
   (`Database.Migrate()`) y siembra datos de ejemplo si la base está vacía.
3. Abrir `https://localhost:xxxx/` (frontend) o `/swagger` (API).

### Opción B — Docker (API + SQL Server en contenedor)

1. Copiar `.env.example` a `.env` y definir una contraseña propia:
   ```powershell
   Copy-Item .env.example .env
   ```
2. Levantar el stack:
   ```powershell
   docker compose up -d --build
   ```
3. La API queda disponible en `http://localhost:8080/` (frontend) y
   `http://localhost:8080/swagger` (API). SQL Server queda expuesto en el
   puerto `1433` si se quiere inspeccionar con una herramienta cliente.
4. El contenedor `api` reintenta la conexión mientras `db` termina de iniciar,
   aplica las migraciones y siembra los datos de ejemplo igual que en local.

Para detener todo: `docker compose down` (agregar `-v` para borrar también los
datos persistidos del volumen de SQL Server).

## Endpoints principales

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/asesores` | Lista todos los asesores |
| POST | `/api/asesores` | Crea un asesor (valida código único y jefe Nivel 1) |
| PUT | `/api/asesores/{id}` | Actualiza un asesor |
| DELETE | `/api/asesores/{id}` | Elimina un asesor (si no tiene subordinados ni clientes) |
| GET | `/api/clientes` | Lista todos los clientes |
| POST | `/api/clientes` | Crea un cliente |
| PUT | `/api/clientes/{id}` | Actualiza un cliente |
| DELETE | `/api/clientes/{id}` | Elimina un cliente |
| GET | `/api/clientes/por-asesor/{asesorId}` | Consulta jerárquica usada por el formulario |

Todas las respuestas usan el mismo formato `{ exito, mensaje, data }`.

## Decisiones técnicas

- **SQL Server + EF Core Code First**: migraciones versionadas en el repo
  (`Migrations/`), reproducibles con `dotnet ef database update` o
  automáticamente al iniciar la app. Para quien prefiera un script SQL plano
  en vez de migraciones, `Database/Test_CreateSchema.sql` (generado con
  `dotnet ef migrations script --idempotent`) crea las tablas y relaciones, y
  `Database/Test_SeedData.sql` carga los mismos datos de prueba que siembra
  `DbSeeder.cs` — ambos verificados contra una base limpia.
- **Un solo proyecto (API + frontend estático)**: cumple "preferiblemente que
  sea una aplicación Web" sin necesidad de levantar un segundo proceso/puerto
  para el cliente; el frontend es JS plano + Bootstrap consumiendo el mismo
  API, útil tanto para correr todo en Docker como para abrir el proyecto
  directamente en Visual Studio.
- **Validaciones de negocio en la capa de servicio**, no solo en el modelo:
  código único, "el jefe inmediato debe ser Nivel 1", no eliminar un asesor
  con subordinados o clientes vinculados.
- **Sin secretos en el repositorio**: la contraseña de SQL Server para Docker
  vive en `.env` (ignorado por git); `appsettings.json` solo trae la cadena de
  conexión local de LocalDB (autenticación integrada, sin contraseña).

## Por qué esta estructura de carpetas (y cuándo cambiaría)

Se organizó **por capa técnica** (`Controllers/`, `Services/`, `DTO/`,
`Models/`, `Data/`) en vez de por feature o por Clean Architecture. Para 2
entidades y ~10 endpoints es la opción correcta: cualquier desarrollador .NET
la reconoce de inmediato, y evita capas de más (no hay un `Repository`
genérico encima de `DbContext`, porque en EF Core ya cumple ese rol).

Si el proyecto creciera a 15-20 entidades, esta organización por tipo de
archivo se vuelve incómoda (un `Controllers/` enorme, saltar entre 4 carpetas
para tocar una sola funcionalidad). Ahí preferiría:
- Carpetas **por feature** (`Features/Clientes/`, `Features/Asesores/`, cada
  una con su Controller + Service + DTO adentro), o
- **Clean Architecture** con proyectos separados (`Domain`, `Application`,
  `Infrastructure`, `Api`) si además hay reglas de negocio complejas o
  múltiples consumidores del dominio.

Tampoco hay proyecto de pruebas unitarias — razonable para una prueba de
tiempo acotado, pero en código de producción sería el primer hueco a cubrir,
empezando por `AsesorService.ValidarAsync` (la regla de "el jefe debe ser
Nivel 1").
