namespace OrdenCompras.Entities.Models;

public class Usuario
{
    public string Id { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Estado { get; set; } = true;
    public string IdRol { get; set; } = "consulta";
    public string Telefono { get; set; } = string.Empty;
    public string UsuarioNombre { get; set; } = string.Empty;
}