using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class RegimenFiscal
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool PersonaFisica { get; set; }

    public bool PersonaMoral { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<RegimenFiscalUsoCfdi> RegimenFiscalUsoCfdis { get; set; } = new List<RegimenFiscalUsoCfdi>();
}
