namespace AkFacturacionAPI.DTOs
{
    public class PagoComplementoSolicitudDTO
    {
        public string CfdiType { get; set; } = "P";
        public string ExpeditionPlace { get; set; }
        public ReceiverDTO Receiver { get; set; }
        public ComplementDTO Complement { get; set; }
    }

    public class ComplementDTO
    {
        public List<PaymentDTO> Payments { get; set; }
    }

    public class PaymentDTO
    {
        public DateTime Date { get; set; }
        public string PaymentForm { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "MXN";
        public List<RelatedDocumentDTO> RelatedDocuments { get; set; }
    }

    public class RelatedDocumentDTO
    {
        public string Uuid { get; set; }
        public string Folio { get; set; }
        public string Currency { get; set; }
        public string PaymentMethod { get; set; }
        public int PartialityNumber { get; set; }
        public decimal PreviousBalanceAmount { get; set; }
        public decimal AmountPaid { get; set; }
    }
}