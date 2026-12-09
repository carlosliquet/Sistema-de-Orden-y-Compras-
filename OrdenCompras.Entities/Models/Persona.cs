namespace OrdenCompras.Entities.Models;

public class Persona
{
    public string Id { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string NumDocumento { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string TipoDocumento { get; set; } = string.Empty;
    public string TipoPersona { get; set; } = string.Empty;
    public bool Estado { get; set; } = true;
}