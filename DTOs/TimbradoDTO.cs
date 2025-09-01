namespace AkFacturacionAPI.DTOs
{
    public class TimbradoSolicitudDTO
    {
        public IssuerDTO Issuer { get; set; }
        public ReceiverDTO Receiver { get; set; }
        public string CfdiType { get; set; }
        public string NameId { get; set; }
        public string ExpeditionPlace { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string PaymentForm { get; set; }
        public string PaymentMethod { get; set; }
        public string Exportation { get; set; }
        public List<ItemDTO> Items { get; set; }
    }

    public class IssuerDTO
    {
        public string Name { get; set; }
        public string Rfc { get; set; }
        public string FiscalRegime { get; set; }
        public string TaxZipCode { get; set; }
    }

    public class ReceiverDTO
    {
        public string Name { get; set; }
        public string Rfc { get; set; }
        public string CfdiUse { get; set; }
        public string FiscalRegime { get; set; }
        public string TaxZipCode { get; set; }
    }

    public class ItemDTO
    {
        public string Quantity { get; set; }
        public string ProductCode { get; set; }
        public string UnitCode { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public string IdentificationNumber { get; set; }
        public string UnitPrice { get; set; }
        public string Subtotal { get; set; }
        public string Total { get; set; }
        public string TaxObject { get; set; }
        public List<TaxDTO> Taxes { get; set; }
    }

    public class TaxDTO
    {
        public string Name { get; set; }
        public string Rate { get; set; }
        public string Total { get; set; }
        public string Base { get; set; }
        public bool IsRetention { get; set; }
        public bool IsFederalTax { get; set; }
    }

    public class TimbradoRespuestaDTO
    {
        public string Id { get; set; }
        public TimbradoComplementDTO Complement { get; set; }
        public string PdfUrl { get; set; } // URL del archivo PDF
        public string XmlUrl { get; set; } // URL del archivo XML
    }
    
    public class TimbradoComplementDTO
    {
        public TaxStampDTO TaxStamp { get; set; }
    }

    public class TaxStampDTO
    {
        public string Uuid { get; set; }
    }

    
    public class CancelacionRespuestaDTO
    {
        public string Status { get; set; }
        public string Uuid { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string AcuseXmlBase64 { get; set; }
    }

    public class CfdiDTO
    {
        public string Id { get; set; }
        public string CfdiType { get; set; }
        public string Type { get; set; }
        public string Folio { get; set; }
        public string Serie { get; set; }
        public string TaxName { get; set; }
        public string Rfc { get; set; }
        public string RfcIssuer { get; set; }
        public DateTime Date { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public string Uuid { get; set; }
        public bool IsActive { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }

}
