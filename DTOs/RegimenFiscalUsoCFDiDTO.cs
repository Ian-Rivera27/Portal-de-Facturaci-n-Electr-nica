using AkFacturacionAPI.Models;

namespace AkFacturacionAPI.DTOs;

public class RegimenFiscalUsoCFDiDTO
{
        public int id { get; set; }
        public int RegimenFiscalId { get; set; }
        public string RegimenFiscalCodigo { get; set; }
        public string RegimenFiscalDescripcion { get; set; }
        public int UsoCFDIId { get; set; }
        public string UsoCFDICodigo { get; set; }
        public string UsoCFDIDescripcion { get; set; }
        public bool PersonaFisica { get; set; }
        public bool PersonaMoral { get; set; }
        public bool Activo { get; set; }
    
}

public class RegimenFiscalUsoCFDiCreateOrUpdateDTO
{
        public string RegimenFiscalCodigo { get; set; }
        public string UsoCFDICodigo { get; set; }
}

