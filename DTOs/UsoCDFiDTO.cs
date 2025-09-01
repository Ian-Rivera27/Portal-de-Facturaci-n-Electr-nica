namespace AkFacturacionAPI.DTOs;

public class UsoCDFiDTO
{
    public int id { get; set; }
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public bool Activo { get; set; }
}

public class UsoCDFiCreateorUpdateDTO
{
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
}