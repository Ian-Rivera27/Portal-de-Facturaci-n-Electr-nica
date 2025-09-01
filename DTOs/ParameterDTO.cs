namespace AkFacturacionAPI.DTOs
{
    public class ParameterDTO
    {
        public int IdParametro { get; set; }
        public string NombreParametro { get; set; }
        public string? DescripcionParametro { get; set; }
        public string ValorParametro { get; set; }
        public string TipoParametro { get; set; }
        public string Categoria { get; set; }
    }

    public class ParameterCreateOrUpdateDTO
    {
        public string NombreParametro { get; set; }
        public string? DescripcionParametro { get; set; }
        public string ValorParametro { get; set; }
        public string TipoParametro { get; set; }
        public string Categoria { get; set; }
    }

    public class ParameterUpdateDTO
    {
        public string ValorParametro { get; set; }
    }


    public class MenuItemDTO
    {
        public int IdPantalla { get; set; }
        public int? IdPadre { get; set; }
        public string NombrePantalla { get; set; }
        public string Icono { get; set; }
        public int Posicion { get; set; }
        public string DireccionPantalla { get; set; }
        public List<MenuItemDTO> SubMenu { get; set; }
    }
}