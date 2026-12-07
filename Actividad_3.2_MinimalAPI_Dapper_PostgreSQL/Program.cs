using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión PostgreSQL.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:4200",
                "http://localhost:8080")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("Frontend");
app.UseSwagger();
app.UseSwaggerUI();

// Crea la tabla automáticamente si todavía no existe.
await using (var connection = new NpgsqlConnection(connectionString))
{
    await connection.OpenAsync();
    await connection.ExecuteAsync("""
        CREATE TABLE IF NOT EXISTS productos (
            id SERIAL PRIMARY KEY,
            nombre VARCHAR(120) NOT NULL,
            descripcion VARCHAR(250),
            precio NUMERIC(12,2) NOT NULL CHECK (precio >= 0),
            stock INTEGER NOT NULL CHECK (stock >= 0)
        );
        """);
}

app.MapGet("/", () => Results.Ok(new
{
    mensaje = "API de productos funcionando con Minimal API, Dapper y PostgreSQL",
    documentacion = "/swagger"
}));

// Consultar todos los productos.
app.MapGet("/api/productos", async () =>
{
    await using var db = new NpgsqlConnection(connectionString);
    var productos = await db.QueryAsync<Producto>(
        "SELECT id, nombre, descripcion, precio, stock FROM productos ORDER BY id DESC");
    return Results.Ok(productos);
});

// Consultar un producto por ID.
app.MapGet("/api/productos/{id:int}", async (int id) =>
{
    await using var db = new NpgsqlConnection(connectionString);
    var producto = await db.QuerySingleOrDefaultAsync<Producto>(
        "SELECT id, nombre, descripcion, precio, stock FROM productos WHERE id = @Id",
        new { Id = id });

    return producto is null
        ? Results.NotFound(new { mensaje = "Producto no encontrado." })
        : Results.Ok(producto);
});

// Registrar un producto.
app.MapPost("/api/productos", async (ProductoRequest request) =>
{
    var validation = Validar(request);
    if (validation is not null)
        return Results.BadRequest(new { mensaje = validation });

    const string sql = """
        INSERT INTO productos (nombre, descripcion, precio, stock)
        VALUES (@Nombre, @Descripcion, @Precio, @Stock)
        RETURNING id, nombre, descripcion, precio, stock;
        """;

    await using var db = new NpgsqlConnection(connectionString);
    var creado = await db.QuerySingleAsync<Producto>(sql, request);
    return Results.Created($"/api/productos/{creado.Id}", creado);
});

// Actualizar un producto existente.
app.MapPut("/api/productos/{id:int}", async (int id, ProductoRequest request) =>
{
    var validation = Validar(request);
    if (validation is not null)
        return Results.BadRequest(new { mensaje = validation });

    const string sql = """
        UPDATE productos
        SET nombre = @Nombre,
            descripcion = @Descripcion,
            precio = @Precio,
            stock = @Stock
        WHERE id = @Id
        RETURNING id, nombre, descripcion, precio, stock;
        """;

    await using var db = new NpgsqlConnection(connectionString);
    var actualizado = await db.QuerySingleOrDefaultAsync<Producto>(
        sql,
        new
        {
            Id = id,
            request.Nombre,
            request.Descripcion,
            request.Precio,
            request.Stock
        });

    return actualizado is null
        ? Results.NotFound(new { mensaje = "Producto no encontrado." })
        : Results.Ok(actualizado);
});

// Eliminar un producto.
app.MapDelete("/api/productos/{id:int}", async (int id) =>
{
    await using var db = new NpgsqlConnection(connectionString);
    var filas = await db.ExecuteAsync(
        "DELETE FROM productos WHERE id = @Id",
        new { Id = id });

    return filas == 0
        ? Results.NotFound(new { mensaje = "Producto no encontrado." })
        : Results.Ok(new { mensaje = "Producto eliminado correctamente." });
});

app.Run();

static string? Validar(ProductoRequest request)
{
    if (string.IsNullOrWhiteSpace(request.Nombre))
        return "El nombre es obligatorio.";
    if (request.Nombre.Trim().Length > 120)
        return "El nombre no debe superar 120 caracteres.";
    if (request.Descripcion?.Length > 250)
        return "La descripción no debe superar 250 caracteres.";
    if (request.Precio < 0)
        return "El precio no puede ser negativo.";
    if (request.Stock < 0)
        return "El stock no puede ser negativo.";
    return null;
}

public record Producto(
    int Id,
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Stock);

public record ProductoRequest(
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Stock);
