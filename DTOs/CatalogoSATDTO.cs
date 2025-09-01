namespace AkFacturacionAPI.DTOs
{

    public class CatalogoSATDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string TipoCatalogo { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        
    }
    
    public class CatalogoSATDTOCreateOrUpdateDTO
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string TipoCatalogo { get; set; }
    }

}