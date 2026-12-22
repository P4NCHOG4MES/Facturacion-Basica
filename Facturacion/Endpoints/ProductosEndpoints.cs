using Inventario.Modelo;
using Inventario.Servicios;

namespace Inventario.Endpoints;

public static class ProductosEndpoints
{
    public static void MapProductos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/productos");

        grupo.MapGet("/", (ProductoRepositorio repo) => Results.Ok(repo.Listar()));

        grupo.MapGet("/{id}", (int id, ProductoRepositorio repo) =>
            repo.Obtener(id) is { } producto ? Results.Ok(producto) : Results.NotFound());

        grupo.MapGet("/categoria/{categoria}", (string categoria, ProductoRepositorio repo) =>
        {
            var filtrados = repo.PorCategoria(categoria);
            return filtrados.Count > 0 ? Results.Ok(filtrados) : Results.NotFound();
        });

        grupo.MapPost("/", (Producto nuevo, ProductoRepositorio repo) =>
        {
            var producto = Normalizar(nuevo);
            if (Validar(producto) is { } errores)
            {
                return Results.ValidationProblem(errores);
            }

            var creado = repo.Agregar(producto);
            return Results.Created($"/api/productos/{creado.Id}", creado);
        });

        grupo.MapPut("/{id}", (int id, Producto datos, ProductoRepositorio repo) =>
        {
            var producto = Normalizar(datos);
            if (Validar(producto) is { } errores)
            {
                return Results.ValidationProblem(errores);
            }

            return repo.Actualizar(id, producto) is null ? Results.NotFound() : Results.NoContent();
        });

        // Ejemplo: PATCH /api/productos/1/stock?cantidadAjuste=-3
        grupo.MapPatch("/{id}/stock", (int id, int cantidadAjuste, ProductoRepositorio repo) =>
        {
            var resultado = repo.AjustarStock(id, cantidadAjuste, out var producto);
            return resultado switch
            {
                ResultadoStock.Ok => Results.Ok(producto),
                ResultadoStock.NoEncontrado => Results.NotFound(),
                _ => Results.Problem("El stock no puede quedar negativo.", statusCode: StatusCodes.Status400BadRequest)
            };
        });

        grupo.MapDelete("/{id}", (int id, ProductoRepositorio repo) =>
            repo.Eliminar(id) ? Results.NoContent() : Results.NotFound());
    }

    // El JSON puede traer nulls aunque las propiedades no lo permitan: se normalizan antes de usarlos.
    private static Producto Normalizar(Producto p) => p with
    {
        Nombre = (p.Nombre ?? string.Empty).Trim(),
        Descripcion = p.Descripcion ?? string.Empty,
        Categoria = (p.Categoria ?? string.Empty).Trim()
    };

    private static Dictionary<string, string[]>? Validar(Producto p)
    {
        var errores = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(p.Nombre)) errores["nombre"] = ["El nombre es obligatorio."];
        if (p.Precio <= 0) errores["precio"] = ["El precio debe ser mayor que 0."];
        if (p.Cantidad < 0) errores["cantidad"] = ["La cantidad no puede ser negativa."];
        return errores.Count > 0 ? errores : null;
    }
}
