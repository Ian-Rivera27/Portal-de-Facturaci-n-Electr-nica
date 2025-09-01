namespace AkFacturacionAPI.DTOs
{
    public class ArchivoDescargadoDTO
    {
        public string ContentEncoding { get; set; }
        public string ContentType { get; set; }
        public int ContentLength { get; set; }
        public string Content { get; set; }
    }

}