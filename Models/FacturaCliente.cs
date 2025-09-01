using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class FacturaCliente
{
    public int Id { get; set; }

    public int? IdCliente { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public decimal? Iva { get; set; }

    public DateTime? FechaAceptacion { get; set; }

    public DateTime? FechaPago { get; set; }

    public bool? Pagada { get; set; }

    public string? UrIpdf { get; set; }

    public string? XmlText { get; set; }

    public bool Status { get; set; }

    public string? Folio { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Total { get; set; }

    public string? UrlXml { get; set; }

    public decimal? MontoPagado { get; set; }

    public virtual ICollection<FacturasPago> FacturasPagos { get; set; } = new List<FacturasPago>();

    public virtual Cliente? IdClienteNavigation { get; set; }
}
