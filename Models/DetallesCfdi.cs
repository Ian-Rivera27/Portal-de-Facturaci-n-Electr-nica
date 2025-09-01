using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class DetallesCfdi
{
    public int Id { get; set; }

    public string Rfcemisor { get; set; } = null!;

    public string Rfcreceptor { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal Cantidad { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime? FechaCancelacion { get; set; }

    public string Vigente { get; set; } = null!;

    public Guid Uuid { get; set; }
}
