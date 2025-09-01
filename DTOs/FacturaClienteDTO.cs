namespace AkFacturacionAPI.DTOs
{
    public class FacturaClienteCreateDTO
    {
        public int IdCliente { get; set; }
        public DateTime FechaAceptacion { get; set; }
        public DateTime FechaPago { get; set; }
        public IFormFile? PdfFile { get; set; }
        public IFormFile XmlFile { get; set; }

    }
    
    public class FacturaClienteRequestDTO
    {
        public int? IdCliente { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public bool? Status { get; set; }
        public bool? Pagada { get; set; }
    }

    public class FacturaClienteDTO
    {
        public int IdFactura { get; set; }
        public DateTime? FechaGeneracion { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Iva { get; set; }
        public bool Status { get; set; }
        public bool? Pagada { get; set; }
        public string Folio { get; set; }
        public int? IdCliente { get; set; }
        public string? NombreCliente { get; set; }
        public string? UrlPDF { get; set; }
        public string? UrlXML { get; set; }
    }

    public class FacturaPagoDTO
    {
        public decimal MontoPago { get; set; }
        public string UrlComplemento { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Now;
    }
    
    public class FacturaPagoCreateDTO
    {
        public int IdFactura { get; set; }
        public decimal MontoPago { get; set; }
        public IFormFile ComplementoFile { get; set; }
        public DateTime? FechaPago { get; set; } = DateTime.Now;
    }

}
