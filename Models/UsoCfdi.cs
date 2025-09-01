using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class UsoCfdi
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<RegimenFiscalUsoCfdi> RegimenFiscalUsoCfdis { get; set; } = new List<RegimenFiscalUsoCfdi>();
}
