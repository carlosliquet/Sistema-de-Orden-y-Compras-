namespace OrdenCompras.Entities.Models;

public class DetalleIngreso
{
    public string Id { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public string IdArticulo { get; set; } = string.Empty;
    public string IdIngreso { get; set; } = string.Empty;
    public double Precio { get; set; }
}