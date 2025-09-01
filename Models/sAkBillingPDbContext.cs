using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AkFacturacionAPI.Models;

public partial class sAkBillingPDbContext : DbContext
{
    public sAkBillingPDbContext()
    {
    }

    public sAkBillingPDbContext(DbContextOptions<sAkBillingPDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CatalogoSat> CatalogoSats { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Correo> Correos { get; set; }

    public virtual DbSet<DetallesCfdi> DetallesCfdis { get; set; }

    public virtual DbSet<FacturaCliente> FacturaClientes { get; set; }

    public virtual DbSet<FacturasPago> FacturasPagos { get; set; }

    public virtual DbSet<LogActividad> LogActividads { get; set; }

    public virtual DbSet<LogError> LogErrors { get; set; }

    public virtual DbSet<LogIngreso> LogIngresos { get; set; }

    public virtual DbSet<Pantalla> Pantallas { get; set; }

    public virtual DbSet<Parametro> Parametros { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Prospecto> Prospectos { get; set; }

    public virtual DbSet<RegimenFiscal> RegimenFiscals { get; set; }

    public virtual DbSet<RegimenFiscalUsoCfdi> RegimenFiscalUsoCfdis { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuarios { get; set; }

    public virtual DbSet<UsoCfdi> UsoCfdis { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Si ya hay una configuración, no se vuelve a configurar
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=IANRIVERA;Database=sAkBillingP;User=sa;Password=pass;TrustServerCertificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogoSat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Catalogo__3213E83FE8676B0F");

            entity.ToTable("CatalogoSAT");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TipoCatalogo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clientes__3213E83F9FE98F68");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("codigoPostal");
            entity.Property(e => e.Contacto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("contacto");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("domicilioFiscal");
            entity.Property(e => e.Extranjero).HasColumnName("extranjero");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Pago).HasColumnName("pago");
            entity.Property(e => e.Rfc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("rfc");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Correo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Correos__3213E83F2001ED81");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adjunto)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Asunto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CorreoDestino)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CuerpoCorreo).IsUnicode(false);
            entity.Property(e => e.HoraCreacion).HasColumnType("datetime");
            entity.Property(e => e.HoraEnvio).HasColumnType("datetime");
        });

        modelBuilder.Entity<DetallesCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Detalles__3214EC070FAF396F");

            entity.ToTable("DetallesCFDi");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estatus).HasMaxLength(10);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaCancelacion).HasColumnType("datetime");
            entity.Property(e => e.Rfcemisor)
                .HasMaxLength(13)
                .HasColumnName("RFCEmisor");
            entity.Property(e => e.Rfcreceptor)
                .HasMaxLength(13)
                .HasColumnName("RFCReceptor");
            entity.Property(e => e.Uuid).HasColumnName("UUID");
            entity.Property(e => e.Vigente).HasMaxLength(10);
        });

        modelBuilder.Entity<FacturaCliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FacturaC__3213E83FC2EA293C");

            entity.ToTable("FacturaCliente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaAceptacion)
                .HasColumnType("datetime")
                .HasColumnName("fechaAceptacion");
            entity.Property(e => e.FechaGeneracion)
                .HasColumnType("datetime")
                .HasColumnName("fechaGeneracion");
            entity.Property(e => e.FechaPago)
                .HasColumnType("datetime")
                .HasColumnName("fechaPago");
            entity.Property(e => e.Folio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("folio");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.Iva)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("iva");
            entity.Property(e => e.MontoPagado)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("montoPagado");
            entity.Property(e => e.Pagada).HasColumnName("pagada");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("total");
            entity.Property(e => e.UrIpdf)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("urIPDF");
            entity.Property(e => e.UrlXml)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("urlXML");
            entity.Property(e => e.XmlText)
                .HasMaxLength(8000)
                .IsUnicode(false)
                .HasColumnName("xmlText");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.FacturaClientes)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK__FacturaCl__idCli__29221CFB");
        });

        modelBuilder.Entity<FacturasPago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Facturas__3213E83F9DD125F6");

            entity.ToTable("FacturasPago");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.FechaPago)
                .HasColumnType("datetime")
                .HasColumnName("fechaPago");
            entity.Property(e => e.IdFactura).HasColumnName("idFactura");
            entity.Property(e => e.MontoPago)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("montoPago");
            entity.Property(e => e.UrlComplemento)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("urlComplemento");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.FacturasPagos)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FacturasP__idFac__2FCF1A8A");
        });

        modelBuilder.Entity<LogActividad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogActiv__3213E83F973EFCE0");

            entity.ToTable("LogActividad");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Accion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion).IsUnicode(false);
            entity.Property(e => e.Elemento).IsUnicode(false);
            entity.Property(e => e.FechaHoraCreacion).HasColumnType("datetime");
            entity.Property(e => e.IdRegistro).HasColumnName("idRegistro");
            entity.Property(e => e.Tabla)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LogError>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogError__3213E83FD286FB73");

            entity.ToTable("LogError");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Detalle).IsUnicode(false);
            entity.Property(e => e.Excepcion)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.FechaHoraCreacion).HasColumnType("datetime");
            entity.Property(e => e.InnerExcepcion)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.Proceso)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LogIngreso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogIngre__3213E83FBF545023");

            entity.ToTable("LogIngreso");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.FechaSalida).HasColumnType("datetime");
            entity.Property(e => e.Terminal)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.LogIngresos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LogIngres__IdUsu__76969D2E");
        });

        modelBuilder.Entity<Pantalla>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pantalla__3213E83FD473435D");

            entity.ToTable("Pantalla");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DireccionPantalla).HasMaxLength(255);
            entity.Property(e => e.Icono).HasMaxLength(100);
            entity.Property(e => e.NombrePantalla).HasMaxLength(100);
        });

        modelBuilder.Entity<Parametro>(entity =>
        {
            entity.HasKey(e => e.IdParametro).HasName("PK__Parametr__9C816E5F999C5533");

            entity.ToTable("Parametro");

            entity.Property(e => e.IdParametro).HasColumnName("idParametro");
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.DescripcionParametro).HasMaxLength(4000);
            entity.Property(e => e.NombreParametro).HasMaxLength(100);
            entity.Property(e => e.TipoParametro).HasMaxLength(50);
            entity.Property(e => e.ValorParametro).HasMaxLength(4000);
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Permiso__3213E83F9E056AEB");

            entity.ToTable("Permiso");

            entity.Property(e => e.Id).HasColumnName("id");

            entity.HasOne(d => d.Pantalla).WithMany(p => p.Permisos)
                .HasForeignKey(d => d.PantallaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Permiso__Pantall__3F466844");

            entity.HasOne(d => d.TipoUsuario).WithMany(p => p.Permisos)
                .HasForeignKey(d => d.TipoUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Permiso__TipoUsu__3E52440B");
        });

        modelBuilder.Entity<Prospecto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Prospect__3213E83F4D51D3B2");

            entity.ToTable("Prospecto");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Comentarios)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Empresa)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Origen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoProyecto)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RegimenFiscal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RegimenF__3214EC0755398C77");

            entity.ToTable("RegimenFiscal");

            entity.Property(e => e.Codigo)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RegimenFiscalUsoCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RegimenF__3214EC07A6699FD3");

            entity.ToTable("RegimenFiscalUsoCFDI");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.UsoCfdiid).HasColumnName("UsoCFDIId");

            entity.HasOne(d => d.RegimenFiscal).WithMany(p => p.RegimenFiscalUsoCfdis)
                .HasForeignKey(d => d.RegimenFiscalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RegimenFi__Regim__236943A5");

            entity.HasOne(d => d.UsoCfdi).WithMany(p => p.RegimenFiscalUsoCfdis)
                .HasForeignKey(d => d.UsoCfdiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RegimenFi__UsoCF__245D67DE");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TipoUsua__3213E83F004F128B");

            entity.ToTable("TipoUsuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TipoDeUsuario).HasMaxLength(50);
        });

        modelBuilder.Entity<UsoCfdi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UsoCFDI__3214EC07B38E976B");

            entity.ToTable("UsoCFDI");

            entity.Property(e => e.Codigo)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3213E83FA79449C8");

            entity.ToTable("Usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amaterno)
                .HasMaxLength(50)
                .HasColumnName("AMaterno");
            entity.Property(e => e.Apaterno)
                .HasMaxLength(50)
                .HasColumnName("APaterno");
            entity.Property(e => e.Area).HasMaxLength(50);
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.ContrasenaTemporal).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.FechaContrasena).HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Numero).HasMaxLength(20);
            entity.Property(e => e.UltimaContrasena).HasMaxLength(255);

            entity.HasOne(d => d.TipoUsuario).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.TipoUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuario__TipoUsu__398D8EEE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
