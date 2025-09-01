using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.DTOs;
using AkFacturacionAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using System.Linq;
using System.Threading.Tasks;

namespace AkFacturacionAPI.Repositories
{
    public class ClienteManagementRepository : IClienteManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;

        public static readonly ReadOnlyCollection<string> RFCRepetibles = new ReadOnlyCollection<string>(new[]
        {
            "XEXX010101000",
            "XAXX010101000"
        });

        public ClienteManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
        {
            _context = context;
            _logManagement = logManagement;
        }

        public async Task<ClienteListResponse> GetAllClientes(int status)
        {
            try
            {
                IQueryable<Cliente> clientesQuery = _context.Clientes;

                if (status == 0)
                {
                    clientesQuery = clientesQuery.Where(c => c.Status == false);
                }
                else if (status == 1)
                {
                    clientesQuery = clientesQuery.Where(c => c.Status == true);
                }

                var clientes = await clientesQuery.Select(c => new ClienteDTO
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        Rfc = c.Rfc,
                        Contacto = c.Contacto,
                        Correo = c.Correo,
                        Telefono = c.Telefono,
                        Observaciones = c.Observaciones,
                        Status = c.Status.GetValueOrDefault(),
                        Pago = c.Pago.GetValueOrDefault(),
                        Extranjero = c.Extranjero.GetValueOrDefault(),
                        DomicilioFiscal = c.DomicilioFiscal,
                        CodigoPostal = c.CodigoPostal
                    })
                    .ToListAsync();
                if (clientes == null || !clientes.Any())
                {
                    return new ClienteListResponse(false, "No se encontraron clientes", null);
                }
                
                _logManagement.ActivityLog("Clientes", "GetAllClientes", 0, "Listado", "Consulta de clientes por estado.");
                return new ClienteListResponse(true, "Usuarios recuperados con éxito", clientes);
        }
        catch (Exception ex)
        {
            _logManagement.ExceptionLog(ex, "Error al recuperar clientes", "GetAllClientes");
            return new ClienteListResponse(false, $"Se produjo un error al recuperar los clientes: {ex.Message}", null);
        }
    }
        
        public async Task<GeneralResponse> InsertCliente(ClienteCreateOrUpdateDTO clienteDTO)
        {
            try
            {
                if (clienteDTO.Extranjero && !RFCRepetibles.Contains(clienteDTO.Rfc))
                {
                    return new GeneralResponse(false, "El cliente extranjero debe utilizar un RFC XEXX010101000 " +
                                                      "o XAXX010101000. Verifique la información e intente nuevamente.");
                }
                var existingClient = await _context.Clientes
                    .FirstOrDefaultAsync(c => c.Nombre == clienteDTO.Nombre);

                if (existingClient != null)
                {
                    return new GeneralResponse(false, "Ya existe un cliente con ese Nombre. Verifique la información e intente nuevamente.");
                }
                var cliente = new Cliente
                {
                    Nombre = clienteDTO.Nombre,
                    Rfc = clienteDTO.Rfc,
                    Contacto = clienteDTO.Contacto,
                    Correo = clienteDTO.Correo,
                    Telefono = clienteDTO.Telefono,
                    Observaciones = clienteDTO.Observaciones,
                    Status = true,
                    Pago = clienteDTO.Pago,
                    Extranjero = clienteDTO.Extranjero,
                    DomicilioFiscal = clienteDTO.DomicilioFiscal,
                    CodigoPostal = clienteDTO.CodigoPostal
                };

                await _context.Clientes.AddAsync(cliente);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog("Clientes", "InsertCliente", cliente.Id, cliente.Nombre, "Cliente Registrado.");
                
                return new GeneralResponse(true, "Cliente creado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al crear el cliente.", "InsertCliente");
                return new GeneralResponse(false, $"Error al crear el cliente: {ex.Message}");
            }
        }

        public async Task<GeneralResponse> UpdateCliente(int id, ClienteCreateOrUpdateDTO clienteDTO)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    return new GeneralResponse(false, "Cliente no encontrado.");
                }
                if (cliente.Extranjero.HasValue && !cliente.Extranjero.Value && clienteDTO.Extranjero)
                {
                    if (string.IsNullOrWhiteSpace(clienteDTO.Rfc) || !RFCRepetibles.Contains(clienteDTO.Rfc))
                    {
                        return new GeneralResponse(false, "Para cambiar a extranjero, debe proporcionar un RFC válido como XEXX010101000 o XAXX010101000.");
                    }
                }
                
                if (!string.IsNullOrWhiteSpace(clienteDTO.Nombre)) cliente.Nombre = clienteDTO.Nombre;
                if (!string.IsNullOrWhiteSpace(clienteDTO.Rfc)) cliente.Rfc = clienteDTO.Rfc;
                if (!string.IsNullOrWhiteSpace(clienteDTO.Contacto)) cliente.Contacto = clienteDTO.Contacto;
                if (!string.IsNullOrWhiteSpace(clienteDTO.Correo)) cliente.Correo = clienteDTO.Correo;
                if (!string.IsNullOrWhiteSpace(clienteDTO.Telefono)) cliente.Telefono = clienteDTO.Telefono;
                if (!string.IsNullOrWhiteSpace(clienteDTO.Observaciones)) cliente.Observaciones = clienteDTO.Observaciones;
                
                if (clienteDTO.Pago > 0) cliente.Pago = clienteDTO.Pago;
                
                if (cliente.Extranjero != clienteDTO.Extranjero) cliente.Extranjero = clienteDTO.Extranjero;

                if (!string.IsNullOrWhiteSpace(clienteDTO.DomicilioFiscal)) cliente.DomicilioFiscal = clienteDTO.DomicilioFiscal;
                if (!string.IsNullOrWhiteSpace(clienteDTO.CodigoPostal)) cliente.CodigoPostal = clienteDTO.CodigoPostal;

                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog("Clientes", "UpdateCliente", id, cliente.Nombre, "Cliente actualizado."
                );

                return new GeneralResponse(true, "Cliente actualizado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al actualizar el cliente", "UpdateCliente");
                return new GeneralResponse(false, $"Error al actualizar el cliente: {ex.Message}");
            }
        }
        

        public async Task<GeneralResponse> StatusCliente(int id, int Status)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return new GeneralResponse(false, "Cliente no encontrado");
                }

                if (Status == 0)
                {
                    cliente.Status = false;
                }
                else if (Status == 1)
                {
                    cliente.Status = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no válido.");
                }

                _context.Clientes.Update(cliente);
                await _context.SaveChangesAsync();

                string action = Status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("Clientes", "StatusCliente", id, cliente.Nombre, $"Cliente {action}.");
                return new GeneralResponse(true,$"Cliente {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del cliente", "StatusCliente");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del cliente: {ex.Message}");
            }
            
        }
    }
}
