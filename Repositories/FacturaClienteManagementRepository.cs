using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Xml;
using Azure.Core;
using static AkFacturacionAPI.DTOs.ServiceResponses;

namespace AkFacturacionAPI.Repositories
{
    public class FacturaClienteManagementRepository : IFacturaClienteManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FacturaClienteManagementRepository(sAkBillingPDbContext context, LogManagement logManagement, IWebHostEnvironment webHostEnvironment,  IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logManagement = logManagement;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GeneralResponse> CreateFacturaCliente(FacturaClienteCreateDTO request)
{
    try
    {
        string xmlContent = await ReadFileContentAsStringAsync(request.XmlFile);
        XmlDocument xmlDocument = new XmlDocument();
        xmlDocument.LoadXml(xmlContent);
        
        var folio = GetXmlNodeValue(xmlDocument, "//cfdi:Comprobante/@Folio");
        var subtotal = decimal.Parse(GetXmlNodeValue(xmlDocument, "//cfdi:Comprobante/@SubTotal"));
        var total = decimal.Parse(GetXmlNodeValue(xmlDocument, "//cfdi:Comprobante/@Total"));
        var iva = total - subtotal;
        var rfcReceptor = GetXmlNodeValue(xmlDocument, "//cfdi:Receptor/@Rfc");
        var uuid = GetXmlNodeValue(xmlDocument, "//cfdi:Complemento/tfd:TimbreFiscalDigital/@UUID");

        if (string.IsNullOrEmpty(uuid))
        {
            return new GeneralResponse(false, "No se encontró el UUID en el XML.");
        }
        
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == request.IdCliente);
        if (cliente == null)
        {
            return new GeneralResponse(false, "Cliente no encontrado.");
        }
        if (!cliente.Rfc.Equals(rfcReceptor, StringComparison.OrdinalIgnoreCase))
        {
            return new GeneralResponse(false, "El RFC del cliente no coincide con el del XML.");
        }
        
        var existeFolio = await _context.FacturaClientes
            .FirstOrDefaultAsync(x => x.Folio.ToUpper() == folio.ToUpper());
        if (existeFolio != null)
        {
            return new GeneralResponse(false, "El folio ya existe.");
        }
        
        string basePath = _webHostEnvironment.ContentRootPath;
        string pdfPath = Path.Combine(basePath, "Documentos", "PDFs");
        string xmlPath = Path.Combine(basePath, "Documentos", "XMLs");

        Directory.CreateDirectory(pdfPath);
        Directory.CreateDirectory(xmlPath);
        
        string xmlFileName = $"{uuid}.xml";
        if (request.XmlFile != null)
        {
            var xmlFilePath = Path.Combine(xmlPath, xmlFileName);
            using (var stream = new FileStream(xmlFilePath, FileMode.Create))
            {
                await request.XmlFile.CopyToAsync(stream);
            }
        }
        
        string pdfFileName = null;
        if (request.PdfFile != null)
        {
            pdfFileName = $"{uuid}.pdf";
            var pdfFilePath = Path.Combine(pdfPath, pdfFileName);
            using (var stream = new FileStream(pdfFilePath, FileMode.Create))
            {
                await request.PdfFile.CopyToAsync(stream);
            }
        }
        
        var factura = new FacturaCliente
        {
            FechaGeneracion = DateTime.Now,
            FechaPago = request.FechaPago,
            FechaAceptacion = request.FechaAceptacion,
            IdCliente = request.IdCliente,
            Iva = iva,
            UrIpdf = pdfFileName,
            UrlXml = xmlFileName,
            XmlText = xmlContent,
            Folio = folio,
            Subtotal = subtotal,
            Total = total,
            Status = true,
            Pagada = false
        };

        await _context.FacturaClientes.AddAsync(factura);
        await _context.SaveChangesAsync();

        _logManagement.ActivityLog("FacturaCliente", "CreateFacturaCliente", factura.Id, factura.Id.ToString(), "Factura del Cliente Registrado.");
        return new GeneralResponse(true, "Factura registrada exitosamente.");
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al crear la factura del cliente.", "CreateFacturaCliente");
        return new GeneralResponse(false, $"Error al registrar la factura: {ex.Message}");
    }
}

        private async Task<string> ReadFileContentAsStringAsync(IFormFile file)
        {
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                return await reader.ReadToEndAsync();
            }
        }

        private string GetXmlNodeValue(XmlDocument xmlDocument, string xPath)
        {
            XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDocument.NameTable);
            nsManager.AddNamespace("cfdi", "http://www.sat.gob.mx/cfd/4");
            nsManager.AddNamespace("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
            XmlNode node = xmlDocument.SelectSingleNode(xPath, nsManager);
            return node?.InnerText ?? throw new Exception($"No se encontró el nodo: {xPath}");
        }
        
        public async Task<FacturaClienteListResponse> GetFacturasCliente(FacturaClienteRequestDTO request)
{
    try
    {
        var query = _context.FacturaClientes.AsQueryable();

        if (request.IdCliente != null)
        {
            query = query.Where(f => f.IdCliente == request.IdCliente);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(f => f.Status == request.Status.Value);
        }

        if (request.FechaDesde != null && request.FechaHasta != null)
        {
            query = query.Where(f =>
                f.FechaGeneracion >= request.FechaDesde && f.FechaGeneracion <= request.FechaHasta);
        }

        if (request.Pagada.HasValue)
        {
            query = query.Where(f => f.Pagada == request.Pagada.Value);
        }

        var facturas = await query
            .Include(f => f.IdClienteNavigation)
            .OrderByDescending(f => f.Id)
            .ToListAsync();
        
        if (!facturas.Any())
        {
            return new FacturaClienteListResponse(false, "No se encontraron facturas con los criterios proporcionados.", null);
        }
        
        var requestInfo = _httpContextAccessor.HttpContext?.Request;
        string baseUrl = $"{requestInfo?.Scheme}://{requestInfo?.Host}";
        
        string pdfBasePath = "/Documentos/PDFs";
        string xmlBasePath = "/Documentos/XMLs";
        
        var facturasDTO = facturas.Select(f => new FacturaClienteDTO
        {
            IdFactura = f.Id,
            FechaGeneracion = f.FechaGeneracion,
            Total = f.Total,
            Subtotal = f.Subtotal,
            Iva = f.Iva,
            Status = f.Status,
            Pagada = f.Pagada,
            Folio = f.Folio,
            IdCliente = f.IdCliente,
            NombreCliente = f.IdClienteNavigation?.Nombre,
            UrlPDF = f.UrIpdf != null ? $"{baseUrl}{pdfBasePath}/{f.UrIpdf.Replace("\\", "/")}" : null,
            UrlXML = f.UrlXml != null ? $"{baseUrl}{xmlBasePath}/{f.UrlXml.Replace("\\", "/")}" : null
        }).ToList();

        _logManagement.ActivityLog("FacturaCliente", "GetFacturasCliente", 0, "Listado", "Consulta de Facturas de Clientes.");
        return new FacturaClienteListResponse(true, "Facturas obtenidas exitosamente.", facturasDTO);
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al recuperar las facturas de los clientes", "GetFacturasCliente");
        return new FacturaClienteListResponse(false, "Error al obtener las facturas: " + ex.Message, null);
    }
}

        public async Task<GeneralResponse> CambiarPagoFactura(int idFactura, int pagada)
        {
            try
            {
                var factura = await _context.FacturaClientes.SingleOrDefaultAsync(f => f.Id == idFactura);
                if (factura==null)
                {
                    return new GeneralResponse(false, "Factura no encontrada.");
                }

                if (pagada == 0)
                {
                    factura.Pagada = false;
                    factura.FechaPago = null;
                }
                
                else if (pagada == 1)
                {
                    factura.Pagada = true;
                    factura.FechaPago = DateTime.Now;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de pago no valido.");
                }

                _context.FacturaClientes.Update(factura);
                await _context.SaveChangesAsync();
                
                string action = pagada == 0 ? "cancelado" : "realizado";
                _logManagement.ActivityLog("FacturaCliente", "CambiarPagoFactura", idFactura, factura.Id.ToString(), $"El pago ha sido {action}.");
                return new GeneralResponse(true, $"El pago ha sido {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del pago", "CambiarPagoFactura");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del pago: {ex.Message}");
            }
        }
        
        public async Task<GeneralResponse> StatusFactura(int idFactura, int status)
        {
            try
            {
                var factura = await _context.FacturaClientes.SingleOrDefaultAsync(f => f.Id == idFactura);
                if (factura==null)
                {
                    return new GeneralResponse(false, "Factura no encontrada.");
                }

                if (status == 0)
                {
                    factura.Status = false;
                }
                
                else if (status == 1)
                {
                    factura.Status = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no valido.");
                }

                _context.FacturaClientes.Update(factura);
                await _context.SaveChangesAsync();
                
                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("FacturaCliente", "StatusFactura", idFactura, factura.Id.ToString(), $"Factura del cliente {action}.");
                return new GeneralResponse(true, $"La factura del cliente ha sido {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del la factura del cliente", "StatusFactura");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del la factura del cliente: {ex.Message}");
            }
        }
        
        public async Task<GeneralResponse> CreatePagoParcial(FacturaPagoCreateDTO request)
{
    try
    {
        var factura = await _context.FacturaClientes.SingleOrDefaultAsync(f => f.Id == request.IdFactura);
        if (factura == null)
        {
            return new GeneralResponse(false, "La factura asociada no existe.");
        }
        
        string basePath = _webHostEnvironment.ContentRootPath;
        string complementosPath = Path.Combine(basePath, "Documentos", "Complementos");
        Directory.CreateDirectory(complementosPath);
        
        int numeroPago = await _context.FacturasPagos
            .Where(p => p.IdFactura == request.IdFactura)
            .CountAsync() + 1;
        
        string complementoFileName = $"AK_{request.IdFactura}_Pago_{numeroPago}.pdf";
        if (request.ComplementoFile != null)
        {
            var complementoFilePath = Path.Combine(complementosPath, complementoFileName);

            using (var stream = new FileStream(complementoFilePath, FileMode.Create))
            {
                await request.ComplementoFile.CopyToAsync(stream);
            }
        }
        
        var nuevoPago = new FacturasPago
        {
            IdFactura = request.IdFactura,
            MontoPago = request.MontoPago,
            UrlComplemento = complementoFileName,
            FechaPago = DateTime.Now,
            Activo = true
        };
        
        await _context.FacturasPagos.AddAsync(nuevoPago);
        await _context.SaveChangesAsync();

        _logManagement.ActivityLog("FacturasPago", "CreatePagoParcial", nuevoPago.Id, nuevoPago.Id.ToString(), "Pago registrado exitosamente.");
        return new GeneralResponse(true, "El pago fue registrado exitosamente.");
    }
    catch (Exception ex)
    {
        _logManagement.ExceptionLog(ex, "Error al registrar el pago de la factura.", "CreatePagoParcial");
        return new GeneralResponse(false, $"Error al registrar el pago: {ex.Message}");
    }
}

        
        public async Task<GeneralResponse> StatusPagoParcial(int idPago)
        {
            try
            {
                var pago = await _context.FacturasPagos.SingleOrDefaultAsync(p => p.Id == idPago);
                if (pago == null)
                {
                    return new GeneralResponse(false, "El pago no existe.");
                }
                pago.Activo = false;
                _context.FacturasPagos.Update(pago);
                await _context.SaveChangesAsync();

                _logManagement.ActivityLog("FacturasPago", "StatusPagoParcial", idPago, pago.Id.ToString(), "Pago desactivado exitosamente.");
                return new GeneralResponse(true, "El pago fue desactivado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al desactivar el pago de la factura.", "StatusPagoParcial");
                return new GeneralResponse(false, $"Error al desactivar el pago: {ex.Message}");
            }
        }


        public async Task<FacturaPagoListResponse> GetPagosParcialesByFactura(int idFactura)
        {
            try
            {
                var factura = await _context.FacturaClientes.SingleOrDefaultAsync(f => f.Id == idFactura);
                if (factura == null)
                {
                    return new FacturaPagoListResponse(false, "Factura no encontrada.", null);
                }
                
                var pagos = await _context.FacturasPagos
                    .Where(p => p.IdFactura == idFactura && p.Activo)
                    .ToListAsync();

                if (!pagos.Any())
                {
                    return new FacturaPagoListResponse(false, "No se encontraron pagos parciales para esta factura.", null);
                }
                
                var requestInfo = _httpContextAccessor.HttpContext?.Request;
                string baseUrl = $"{requestInfo?.Scheme}://{requestInfo?.Host}";
                string complementosBasePath = "/Documentos/Complementos";
                
                var pagosDTO = pagos.Select(p => new FacturaPagoDTO
                {
                    MontoPago = p.MontoPago,
                    UrlComplemento = $"{baseUrl}{complementosBasePath}/{p.UrlComplemento.Replace("\\", "/")}",
                    FechaPago = p.FechaPago
                }).ToList();

                _logManagement.ActivityLog("FacturasPago", "GetPagosParcialesByFactura", idFactura, "Listado", "Consulta de pagos parciales.");
                return new FacturaPagoListResponse(true, "Pagos parciales obtenidos exitosamente.", pagosDTO);
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar los pagos parciales", "GetPagosParcialesByFactura");
                return new FacturaPagoListResponse(false, $"Error al obtener los pagos parciales: {ex.Message}", null);
            }
        }


    }
}
