using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class CatalogoSat
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string TipoCatalogo { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }
}
