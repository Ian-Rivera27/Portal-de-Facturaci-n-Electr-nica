using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class RegimenFiscalUsoCfdi
{
    public int Id { get; set; }

    public int RegimenFiscalId { get; set; }

    public int UsoCfdiid { get; set; }

    public bool Activo { get; set; }

    public virtual RegimenFiscal RegimenFiscal { get; set; } = null!;

    public virtual UsoCfdi UsoCfdi { get; set; } = null!;
}
