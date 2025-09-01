namespace AkFacturacionAPI.DTOs;

public class ProspectoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Telefono { get; set; }
    public string Empresa { get; set; }
    public string? Origen { get; set; }
    public short? Descuento { get; set; }
    public bool ClienteConsolidado { get; set; }
    public DateTime Fecha { get; set; }
    public bool Activo { get; set; }
    public string? TipoProyecto { get; set; }
    public string? Comentarios { get; set; }

}

public class ProspectoCreateOrUpdateDTO
{
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Telefono { get; set; }
    public string Empresa { get; set; }
    public string? Origen { get; set; }
    public bool ClienteConsolidado { get; set; }
    public string? TipoProyecto { get; set; }
    public string? Comentarios { get; set; }
}