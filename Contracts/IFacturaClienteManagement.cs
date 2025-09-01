using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;
namespace AkFacturacionAPI.Contracts
{
    public interface IFacturaClienteManagement
    {
        Task<GeneralResponse> CreateFacturaCliente(FacturaClienteCreateDTO request);
        Task<FacturaClienteListResponse> GetFacturasCliente(FacturaClienteRequestDTO request);
        Task<GeneralResponse> CambiarPagoFactura(int idFactura, int pagada);
        Task<GeneralResponse> StatusFactura(int idFactura, int status);
        Task<GeneralResponse> CreatePagoParcial(FacturaPagoCreateDTO request);
        Task<GeneralResponse> StatusPagoParcial(int idPago);
        Task<FacturaPagoListResponse> GetPagosParcialesByFactura(int idFactura);
    }
}
