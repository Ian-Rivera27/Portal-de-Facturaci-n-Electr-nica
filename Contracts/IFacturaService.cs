using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;
namespace AkFacturacionAPI.Contracts
{
    public interface IFacturaService
    {
        Task<GeneralResponse> TimbrarFacturaAsync(TimbradoSolicitudDTO solicitud);
        
        Task<TimbradoRespuestaDTO> TimbrarComplementoPagoAsync(PagoComplementoSolicitudDTO solicitud);
        
        Task<GeneralResponse> CancelarCfdiAsync(string cfdiId, string type, string motive, string? uuidReplacement = null);
        
        Task<FacturaListResponse> ObtenerCfdisAsync(string type, DateTime? startDate = null, DateTime? endDate = null, string? receptorRfc = null);


    }
}