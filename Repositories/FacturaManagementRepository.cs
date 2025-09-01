using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using static AkFacturacionAPI.DTOs.ServiceResponses;


namespace AkFacturacionAPI.Repositories
{
    public class FacturaManagementRepository : IFacturaService
    {
        private readonly HttpClient _httpClient;
        private readonly sAkBillingPDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FacturaManagementRepository(HttpClient httpClient, sAkBillingPDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        
        public async Task<GeneralResponse> TimbrarFacturaAsync(TimbradoSolicitudDTO solicitud)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("3/cfdis", solicitud);
                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Respuesta de Facturama: {responseBody}");

                if (!response.IsSuccessStatusCode)
                {
                    return new GeneralResponse(false, $"Error al timbrar la factura: {response.ReasonPhrase}");
                }

                var timbradoRespuesta = await response.Content.ReadFromJsonAsync<TimbradoRespuestaDTO>();
                var archivos = await DescargarArchivosAsync(timbradoRespuesta.Id);
                timbradoRespuesta.PdfUrl = archivos.PdfUrl;
                timbradoRespuesta.XmlUrl = archivos.XmlUrl;

                await InsertarDetalleCFDIAsync(timbradoRespuesta, solicitud);

                return new GeneralResponse(true, "Factura timbrada exitosamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new GeneralResponse(false, "Ocurrió un error al procesar la solicitud.");
            }
        }

        
        private async Task<(string PdfUrl, string XmlUrl)> DescargarArchivosAsync(string cfdiId)
{
    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "archivos");
    if (!Directory.Exists(folderPath))
    {
        Directory.CreateDirectory(folderPath);
    }

    string pdfFilePath = Path.Combine(folderPath, $"{cfdiId}.pdf");
    string xmlFilePath = Path.Combine(folderPath, $"{cfdiId}.xml");
    
    var pdfResponse = await _httpClient.GetAsync($"cfdi/pdf/issued/{cfdiId}");
    if (pdfResponse.IsSuccessStatusCode)
    {
        var pdfJson = await pdfResponse.Content.ReadAsStringAsync();
        var pdfData = System.Text.Json.JsonSerializer.Deserialize<ArchivoDescargadoDTO>(pdfJson);

        if (pdfData != null && pdfData.ContentEncoding == "base64")
        {
            var pdfContent = Convert.FromBase64String(pdfData.Content);
            await File.WriteAllBytesAsync(pdfFilePath, pdfContent);
            Console.WriteLine($"Archivo PDF guardado correctamente: {cfdiId}.pdf");
        }
    }
    else
    {
        Console.WriteLine($"Error al descargar el PDF: {pdfResponse.StatusCode}");
    }
    
    var xmlResponse = await _httpClient.GetAsync($"cfdi/xml/issued/{cfdiId}");
    if (xmlResponse.IsSuccessStatusCode)
    {
        var xmlJson = await xmlResponse.Content.ReadAsStringAsync();
        var xmlData = System.Text.Json.JsonSerializer.Deserialize<ArchivoDescargadoDTO>(xmlJson);

        if (xmlData != null && xmlData.ContentEncoding == "base64")
        {
            var xmlContent = Convert.FromBase64String(xmlData.Content);
            await File.WriteAllBytesAsync(xmlFilePath, xmlContent);
            Console.WriteLine($"Archivo XML guardado correctamente: {cfdiId}.xml");
        }
    }
    else
    {
        Console.WriteLine($"Error al descargar el XML: {xmlResponse.StatusCode}");
    }
    
    var request = _httpContextAccessor.HttpContext?.Request;
    var baseUrl = $"{request?.Scheme}://{request?.Host}";
    
    var pdfUrl = $"{baseUrl}/archivos/{cfdiId}.pdf";
    var xmlUrl = $"{baseUrl}/archivos/{cfdiId}.xml";

    return (PdfUrl: pdfUrl, XmlUrl: xmlUrl);
}
        
        public async Task<TimbradoRespuestaDTO> TimbrarComplementoPagoAsync(PagoComplementoSolicitudDTO solicitud)
        {
            var response = await _httpClient.PostAsJsonAsync("3/cfdis", solicitud);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al timbrar el complemento de pago: {response.ReasonPhrase}. Detalles: {errorContent}");
            }

            return await response.Content.ReadFromJsonAsync<TimbradoRespuestaDTO>();
        }
        
        private async Task InsertarDetalleCFDIAsync(TimbradoRespuestaDTO respuesta, TimbradoSolicitudDTO solicitud)
        {
            var detalle = new DetallesCfdi
            {
                Rfcemisor= solicitud.Issuer.Rfc,
                Rfcreceptor = solicitud.Receiver.Rfc,
                Fecha = DateTime.Now,
                Cantidad = solicitud.Items.Sum(i => decimal.Parse(i.Subtotal)),
                Estatus = "Activo",
                Vigente = "Vigente",
                Uuid = Guid.Parse(respuesta.Complement.TaxStamp.Uuid)
            };

            _context.DetallesCfdis.Add(detalle);
            await _context.SaveChangesAsync();
        }
        
        public async Task<GeneralResponse> CancelarCfdiAsync(string cfdiId, string type, string motive, string? uuidReplacement = null)
        {
            try
            {
                var url = $"cfdi/{cfdiId}?type={type}&motive={motive}";
                if (!string.IsNullOrEmpty(uuidReplacement))
                    url += $"&uuidReplacement={uuidReplacement}";

                var response = await _httpClient.DeleteAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return new GeneralResponse(false, $"Error al cancelar el CFDI: {response.ReasonPhrase}");
                }

                await ActualizarDetalleCFDIAsync(cfdiId);
                return new GeneralResponse(true, "CFDI cancelado exitosamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new GeneralResponse(false, "Ocurrió un error al intentar cancelar el CFDI.");
            }
        }

        
        private async Task ActualizarDetalleCFDIAsync(string cfdiId)
        {
            var detalle = await _context.DetallesCfdis.FirstOrDefaultAsync(d => d.Uuid.ToString() == cfdiId);

            if (detalle != null)
            {
                detalle.Estatus = "Cancelado";
                detalle.Vigente = "Cancelado";
                detalle.FechaCancelacion = DateTime.Now;

                _context.DetallesCfdis.Update(detalle);
                await _context.SaveChangesAsync();
            }
        }
        
        public async Task<FacturaListResponse> ObtenerCfdisAsync(string type, DateTime? startDate = null, DateTime? endDate = null, string? receptorRfc = null)
        {
            var queryParams = $"?type={type}";
            if (startDate.HasValue) queryParams += $"&startDate={startDate:yyyy-MM-dd}";
            if (endDate.HasValue) queryParams += $"&endDate={endDate:yyyy-MM-dd}";
            if (!string.IsNullOrEmpty(receptorRfc)) queryParams += $"&receptorRfc={receptorRfc}";

            var response = await _httpClient.GetAsync($"cfdi{queryParams}");
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Respuesta de Facturama: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new FacturaListResponse(false, $"Error al consultar los CFDIs: {response.ReasonPhrase}. Detalles: {errorContent}", null);
            }

            var cfdis = await response.Content.ReadFromJsonAsync<List<CfdiDTO>>();
            return new FacturaListResponse(true, "Consulta exitosa", cfdis);
        }

    }
}
