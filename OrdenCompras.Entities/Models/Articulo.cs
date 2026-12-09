namespace OrdenCompras.Entities.Models;

public class Articulo
{
    public string Id { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Estado { get; set; } = true;
    public string IdCategoria { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public double PrecioVenta { get; set; }
    public int Stock { get; set; }
}