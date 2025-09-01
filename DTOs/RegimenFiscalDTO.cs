namespace AkFacturacionAPI.DTOs;

public class RegimenFiscalDTO
{
    public int id { get; set; }
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public bool PersonaFisica { get; set; }
    public bool PersonaMoral { get; set; }
    public bool Activo { get; set; }
}

public class RegimenFiscalUpdateOrCreateDTO
{
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public bool PersonaFisica { get; set; }
    public bool PersonaMoral { get; set; }
}