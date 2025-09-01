using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class Pantalla
{
    public int Id { get; set; }

    public int? PadreId { get; set; }

    public string NombrePantalla { get; set; } = null!;

    public string DireccionPantalla { get; set; } = null!;

    public string? Icono { get; set; }

    public int? Posicion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();
}
