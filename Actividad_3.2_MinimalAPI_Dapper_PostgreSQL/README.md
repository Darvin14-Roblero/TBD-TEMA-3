# Actividad 3.2 – Minimal API + Dapper + PostgreSQL

API REST para administrar productos. Está preparada con ASP.NET Core Minimal API, Dapper y PostgreSQL. Incluye operaciones CRUD y documentación Swagger.

## Requisitos

- .NET 8 SDK
- PostgreSQL instalado y en ejecución
- Visual Studio Code o Visual Studio
- Una base de datos PostgreSQL; la aplicación crea automáticamente la tabla `productos`.

## 1. Configurar PostgreSQL

Abre `appsettings.json` y cambia `CAMBIA_ESTA_CONTRASENA` por la contraseña de tu usuario PostgreSQL.

Ejemplo:
`Host=localhost;Port=5432;Database=actividad32_db;Username=postgres;Password=TuContraseña`

Crea la base de datos `actividad32_db` desde DBeaver ejecutando:

```sql
CREATE DATABASE actividad32_db;
```

La tabla `productos` se crea automáticamente al iniciar la API.

## 2. Ejecutar la API

Abre una terminal en la carpeta donde está este archivo `.csproj` y ejecuta:

```powershell
dotnet restore
dotnet run
```

En la terminal aparecerá la dirección local asignada por ASP.NET Core. Abre esa dirección y agrega `/swagger` para ver y probar los endpoints.

## 3. Endpoints disponibles

| Método | Ruta | Función |
|---|---|---|
| GET | `/api/productos` | Consultar todos los productos |
| GET | `/api/productos/{id}` | Consultar un producto |
| POST | `/api/productos` | Registrar un producto |
| PUT | `/api/productos/{id}` | Actualizar un producto |
| DELETE | `/api/productos/{id}` | Eliminar un producto |

### JSON para registrar o actualizar

```json
{
  "nombre": "Laptop",
  "descripcion": "Laptop HP",
  "precio": 12000,
  "stock": 8
}
```

## 4. Conectar un frontend

La API utiliza la ruta `/api/productos`, compatible con un frontend que realice solicitudes HTTP a esa ruta. Si el frontend se ejecuta en otro puerto, agrega su origen a la política CORS llamada `Frontend` en `Program.cs`.

## Notas

- No se incluye `bin`, `obj` ni paquetes descargados; se generan al ejecutar `dotnet restore`.
- No subas contraseñas reales a GitHub. Antes de publicar el repositorio, reemplaza la contraseña por una variable de entorno o configuración local no versionada.
- La API usa consultas parametrizadas de Dapper para evitar concatenar directamente los datos recibidos en las instrucciones SQL.
