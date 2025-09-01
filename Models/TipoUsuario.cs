using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class TipoUsuario
{
    public int Id { get; set; }

    public string TipoDeUsuario { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
