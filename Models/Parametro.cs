using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class Parametro
{
    public int IdParametro { get; set; }

    public string NombreParametro { get; set; } = null!;

    public string? DescripcionParametro { get; set; }

    public string? ValorParametro { get; set; }

    public string TipoParametro { get; set; } = null!;

    public string Categoria { get; set; } = null!;
}
