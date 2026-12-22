using System.Text.Json;
using Inventario.Modelo;

namespace Inventario.Servicios;

public enum ResultadoStock { Ok, NoEncontrado, StockInsuficiente }

/// <summary>
/// Almacén de productos que se guarda solo en un archivo JSON (no necesita base de datos).
/// Es seguro con varias peticiones a la vez: todo acceso pasa por un candado y los productos
/// son inmutables, así que lo que se devuelve nunca cambia mientras otra petición lo serializa.
/// </summary>
public sealed class ProductoRepositorio
{
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly Dictionary<int, Producto> _productos = new();
    private readonly object _candado = new();
    private readonly string _ruta;
    private int _ultimoId;

    public ProductoRepositorio(string ruta)
    {
        _ruta = ruta;
        if (File.Exists(_ruta))
        {
            Cargar();
        }
        else
        {
            Sembrar();
        }
    }

    /// <summary>Primera ejecución: carga los productos de ejemplo y crea el archivo.</summary>
    private void Sembrar()
    {
        foreach (var producto in CatalogoInicial.Crear())
        {
            _productos[producto.Id] = producto;
        }
        _ultimoId = _productos.Keys.Max();
        Guardar();
    }

    /// <summary>Lee el archivo al arrancar. Si está dañado, lo aparta como .corrupto y empieza vacío.</summary>
    private void Cargar()
    {
        try
        {
            var lista = JsonSerializer.Deserialize<List<Producto>>(File.ReadAllText(_ruta), Opciones) ?? [];
            foreach (var producto in lista)
            {
                _productos[producto.Id] = producto;
            }
            _ultimoId = _productos.Count > 0 ? _productos.Keys.Max() : 0;
        }
        catch (JsonException)
        {
            _productos.Clear();
            File.Move(_ruta, _ruta + ".corrupto", overwrite: true);
        }
    }

    /// <summary>Escribe a un archivo temporal y lo renombra, para no dejar el JSON a medias si algo falla.</summary>
    private void Guardar()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);
        var temporal = _ruta + ".tmp";
        File.WriteAllText(temporal, JsonSerializer.Serialize(_productos.Values.OrderBy(p => p.Id), Opciones));
        File.Move(temporal, _ruta, overwrite: true);
    }

    public IReadOnlyList<Producto> Listar()
    {
        lock (_candado)
        {
            return _productos.Values.OrderBy(p => p.Id).ToList();
        }
    }

    public Producto? Obtener(int id)
    {
        lock (_candado)
        {
            return _productos.GetValueOrDefault(id);
        }
    }

    public IReadOnlyList<Producto> PorCategoria(string categoria)
    {
        lock (_candado)
        {
            return _productos.Values
                .Where(p => string.Equals(p.Categoria, categoria, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Id)
                .ToList();
        }
    }

    public Producto Agregar(Producto nuevo)
    {
        lock (_candado)
        {
            var producto = nuevo with { Id = ++_ultimoId, FechaIngreso = DateTime.UtcNow };
            _productos[producto.Id] = producto;
            Guardar();
            return producto;
        }
    }

    /// <summary>Reemplaza los datos editables. Devuelve null si el producto no existe.</summary>
    public Producto? Actualizar(int id, Producto datos)
    {
        lock (_candado)
        {
            if (!_productos.TryGetValue(id, out var actual))
            {
                return null;
            }

            var actualizado = actual with
            {
                Nombre = datos.Nombre,
                Descripcion = datos.Descripcion,
                Precio = datos.Precio,
                Cantidad = datos.Cantidad,
                Categoria = datos.Categoria
            };
            _productos[id] = actualizado;
            Guardar();
            return actualizado;
        }
    }

    /// <summary>Suma (o resta, si es negativo) unidades al stock sin dejarlo por debajo de cero.</summary>
    public ResultadoStock AjustarStock(int id, int ajuste, out Producto? producto)
    {
        lock (_candado)
        {
            producto = null;
            if (!_productos.TryGetValue(id, out var actual))
            {
                return ResultadoStock.NoEncontrado;
            }

            long nueva = (long)actual.Cantidad + ajuste;
            if (nueva < 0 || nueva > int.MaxValue)
            {
                return ResultadoStock.StockInsuficiente;
            }

            producto = actual with { Cantidad = (int)nueva };
            _productos[id] = producto;
            Guardar();
            return ResultadoStock.Ok;
        }
    }

    public bool Eliminar(int id)
    {
        lock (_candado)
        {
            if (!_productos.Remove(id))
            {
                return false;
            }

            Guardar();
            return true;
        }
    }
}
