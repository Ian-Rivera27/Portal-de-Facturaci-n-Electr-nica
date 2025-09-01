using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.Models;
using AkFacturacionAPI.DTOs;
using static AkFacturacionAPI.DTOs.ServiceResponses;
using Microsoft.EntityFrameworkCore;

namespace AkFacturacionAPI.Repositories
{
    public class ProspectoManagementRepository : IProspectoManagement
    {
        private readonly sAkBillingPDbContext _context;
        private readonly LogManagement _logManagement;

        public ProspectoManagementRepository(sAkBillingPDbContext context, LogManagement logManagement)
        {
            _context = context;
            _logManagement = logManagement;
        }

        public async Task<ProspectoListResponse> GetProspectos(int status)
        {
            try
            {
                IQueryable<Prospecto> queryProspecto = _context.Prospectos;

                if (status == 0)
                {
                    queryProspecto = queryProspecto.Where(p => !p.Activo);
                }
                else if (status == 1)
                {
                    queryProspecto = queryProspecto.Where(p => p.Activo);
                }
                
                var prospecto = await queryProspecto.Select(p => new ProspectoDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Correo = p.Correo,
                    Telefono = p.Telefono,
                    Empresa = p.Empresa,
                    Origen = p.Origen,
                    Descuento = p.Descuento,
                    ClienteConsolidado = p.ClienteConsolidado,
                    Fecha = p.Fecha,
                    Activo = p.Activo,
                    TipoProyecto = p.TipoProyecto,
                    Comentarios = p.Comentarios,
                }).ToListAsync();

                if (prospecto == null || !prospecto.Any())
                {
                    return new ProspectoListResponse(false, "No se encontraron prospectos.", null);
                }

                _logManagement.ActivityLog("Prospecto", "GetProspectos", 0, "Listado", "Consulta de prospectos por estado.");
                return new ProspectoListResponse(true, "Prospectos recuperados con exito", prospecto);
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al recuperar prospectos", "GetProspectos");
                return new ProspectoListResponse(false, $"$Se produjo un error al recuperar prospectos: {ex.Message}",
                    null);
            }
        }

        public async Task<GeneralResponse> CreateProspecto(ProspectoCreateOrUpdateDTO prospectoDTO)
        {
            try
            {
                var existeCorreo = await _context.Prospectos
                    .FirstOrDefaultAsync(x=>x.Correo.ToUpper() == prospectoDTO.Correo.ToUpper());
                
                var existeEmpresa = await _context.Prospectos
                    .FirstOrDefaultAsync(x=>x.Empresa.ToUpper() == prospectoDTO.Empresa.ToUpper());

                if (existeCorreo != null)
                {
                    return new GeneralResponse(false, "El correo electronico ya esta en uso.");
                }
                else if (existeEmpresa != null)
                {
                    return new GeneralResponse(false, "La empresa ya esta registrada.");
                }

                var prospecto = new Prospecto
                {
                    Nombre = prospectoDTO.Nombre,
                    Correo = prospectoDTO.Correo,
                    Telefono = prospectoDTO.Telefono,
                    Empresa = prospectoDTO.Empresa,
                    Origen = prospectoDTO.Origen,
                    Descuento = GetDiscountAmount(),
                    ClienteConsolidado = prospectoDTO.ClienteConsolidado,
                    Fecha = DateTime.Now,
                    Activo = true,
                    TipoProyecto = prospectoDTO.TipoProyecto,
                    Comentarios = prospectoDTO.Comentarios
                };

                await _context.Prospectos.AddAsync(prospecto);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog("Prospecto", "CreateProspecto", prospecto.Id, prospecto.Nombre, "Prospecto Registrado.");
                
                return new GeneralResponse(true, "Prospecto creado exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al crear el prospecto.", "CreateProspecto");
                return new GeneralResponse(false, $"Error al crear el prospecto: {ex.Message}");
            }
            
        }

        public async Task<GeneralResponse> UpdateProspecto(int id, ProspectoCreateOrUpdateDTO prospectoDTO)
        {
            try
            {
                var prospecto = await _context.Prospectos.SingleOrDefaultAsync(p => p.Id == id);
                if (prospecto == null)
                {
                    return new GeneralResponse(false, "Prospecto no encontrado");
                }

                if (!prospecto.Activo)
                {
                    return new GeneralResponse(false, "No se puede editar el prospecto. El prospecto está inactivo.");
                }

                if (!string.IsNullOrWhiteSpace(prospectoDTO.Nombre)) prospecto.Nombre = prospectoDTO.Nombre;
                if (!string.IsNullOrWhiteSpace(prospectoDTO.Correo)) prospecto.Correo = prospectoDTO.Correo;
                if (!string.IsNullOrWhiteSpace(prospectoDTO.Telefono)) prospecto.Telefono = prospectoDTO.Telefono;
                if (!string.IsNullOrWhiteSpace(prospectoDTO.Empresa)) prospecto.Empresa = prospectoDTO.Empresa;
                if (!string.IsNullOrWhiteSpace(prospectoDTO.Origen)) prospecto.Origen = prospectoDTO.Origen;
                if (prospecto.ClienteConsolidado != prospectoDTO.ClienteConsolidado) prospecto.ClienteConsolidado = prospectoDTO.ClienteConsolidado;

                _context.Prospectos.Update(prospecto);
                await _context.SaveChangesAsync();
                
                _logManagement.ActivityLog(
                    "Prospecto", 
                    "UpdateProspecto", 
                    id, 
                    prospecto.Nombre, 
                    "Prospecto actualizado."
                );

                return new GeneralResponse(true, "Prospecto actualizado con exito");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al actualizar el prospecto", "UpdateProspecto");
                return new GeneralResponse(false, $"Error al actualizar el prospecto: {ex.Message}");
            }
        }

        public async Task<GeneralResponse> StatusProspecto(int id, int status)
        {
            try
            {
                var prospecto = await _context.Prospectos.SingleOrDefaultAsync(p => p.Id == id);
                if (prospecto == null)
                {
                    return new GeneralResponse(false, "Prospecto no encontrado");
                }

                if (status == 0)
                {
                    prospecto.Activo = false;
                }
                else if (status == 1)
                {
                    prospecto.Activo = true;
                }
                else
                {
                    return new GeneralResponse(false, "Valor de estado no valido.");
                }

                _context.Prospectos.Update(prospecto);
                await _context.SaveChangesAsync();
                
                string action = status == 0 ? "desactivado" : "activado";
                _logManagement.ActivityLog("Prospecto", "StatusProspecto", id, prospecto.Nombre, $"Prospecto {action}.");
                return new GeneralResponse(true, $"Prospecto {action} exitosamente.");
            }
            catch (Exception ex)
            {
                _logManagement.ExceptionLog(ex, "Error al cambiar estado del prospecto", "StatusProspecto");
                return new GeneralResponse(false, $"Se produjo un error al cambiar el estado del prospecto: {ex.Message}");
            }
        }
        
        public short GetDiscountAmount()
        {
            short discount = 0;

            try
            {
                List<DiscountConfig> discountConfigs = new List<DiscountConfig>
                {
                    new DiscountConfig { Discount = 5, Probability = 0.70, CurrentCount = 0, Max = 0 },
                    new DiscountConfig { Discount = 10, Probability = 0.15, CurrentCount = 0, Max = 0 },
                    new DiscountConfig { Discount = 15, Probability = 0.07, CurrentCount = 0, Max = 7 },
                    new DiscountConfig { Discount = 20, Probability = 0.03, CurrentCount = 0, Max = 3 }
                };

                List<KeyValuePair<short, double>> elements = new List<KeyValuePair<short, double>>();
                
                var discountCounts = _context.Prospectos
                    .GroupBy(p => p.Descuento)
                    .Select(g => new { Descuento = g.Key, Count = g.Count() })
                    .ToList();

                foreach (var config in discountConfigs)
                {
                    var currentCount = discountCounts.FirstOrDefault(d => d.Descuento == config.Discount)?.Count ?? 0;
                    config.CurrentCount = currentCount;

                    if (config.Max > 0 && config.CurrentCount <= config.Max)
                    {
                        elements.Add(new KeyValuePair<short, double>(config.Discount, config.Probability));
                    }
                    else if (config.Max == 0)
                    {
                        elements.Add(new KeyValuePair<short, double>(config.Discount, config.Probability));
                    }
                }
                
                Random r = new Random();
                double diceRoll = r.NextDouble();
                double cumulative = 0.0;

                foreach (var element in elements)
                {
                    cumulative += element.Value;
                    if (diceRoll < cumulative)
                    {
                        discount = element.Key;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return discount;
        }
        

    }
    public class DiscountConfig
    {
        public short Discount { get; set; }
        public double Probability { get; set; }
        public int CurrentCount { get; set; }
        public int Max { get; set; }
    }

}
