namespace AkFacturacionAPI.DTOs
{
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Rfc { get; set; }
        public string Contacto { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Observaciones { get; set; }
        public bool Status { get; set; }
        public int Pago { get; set; }
        public bool Extranjero { get; set; }
        public string DomicilioFiscal { get; set; }
        public string CodigoPostal { get; set; }
    }

    public class ClienteCreateOrUpdateDTO
    {
        public string Nombre { get; set; }
        public string Rfc { get; set; }
        public string Contacto { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Observaciones { get; set; }
        public int Pago { get; set; }
        public bool Extranjero { get; set; }
        public string DomicilioFiscal { get; set; }
        public string CodigoPostal { get; set; }
    }

    public class DeleteActivateClienteDTO
    {
        public bool Status { get; set; }
    }
}