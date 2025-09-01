using System;
using System.Collections.Generic;

namespace AkFacturacionAPI.Models;

public partial class Correo
{
    public int Id { get; set; }

    public string CorreoDestino { get; set; } = null!;

    public string Asunto { get; set; } = null!;

    public string CuerpoCorreo { get; set; } = null!;

    public bool Enviado { get; set; }

    public DateTime HoraCreacion { get; set; }

    public string? Adjunto { get; set; }

    public DateTime? HoraEnvio { get; set; }
}
