namespace Inventario.Modelo;

/// <summary>Producto del inventario. Es inmutable: para cambiarlo se crea una copia con "with".</summary>
public record Producto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public decimal Precio { get; init; }
    public int Cantidad { get; init; }
    public string Categoria { get; init; } = string.Empty;
    public DateTime FechaIngreso { get; init; }
}
