using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class FacturasPago
{
    public int Id { get; set; }

    public int IdFactura { get; set; }

    public decimal MontoPago { get; set; }

    public string UrlComplemento { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public bool Activo { get; set; }

    public virtual FacturaCliente IdFacturaNavigation { get; set; } = null!;
}
