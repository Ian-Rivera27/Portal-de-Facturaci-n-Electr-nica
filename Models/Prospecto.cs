using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class Prospecto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Empresa { get; set; } = null!;

    public string? Origen { get; set; }

    public short? Descuento { get; set; }

    public bool ClienteConsolidado { get; set; }

    public DateTime Fecha { get; set; }

    public bool Activo { get; set; }

    public string? TipoProyecto { get; set; }

    public string? Comentarios { get; set; }
}
