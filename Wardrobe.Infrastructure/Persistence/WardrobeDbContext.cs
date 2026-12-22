using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence;

public class WardrobeDbContext : DbContext
{
    public WardrobeDbContext(DbContextOptions<WardrobeDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Destinatario> Destinatarios => Set<Destinatario>();
    public DbSet<TipoPrenda> TiposPrenda => Set<TipoPrenda>();
    public DbSet<EsquemaMedida> EsquemasMedidas => Set<EsquemaMedida>();
    public DbSet<MedidaDestinatario> MedidasDestinatario => Set<MedidaDestinatario>();
    public DbSet<Cotizacion> Cotizaciones => Set<Cotizacion>();
    public DbSet<CotizacionDetalle> CotizacionDetalles => Set<CotizacionDetalle>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoPrenda> PedidoPrendas => Set<PedidoPrenda>();
    public DbSet<PedidoObservacion> PedidoObservaciones => Set<PedidoObservacion>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<CompraMaterial> ComprasMaterial => Set<CompraMaterial>();
    public DbSet<CompraMaterialDetalle> CompraMaterialDetalles => Set<CompraMaterialDetalle>();
    public DbSet<AsignacionMaterial> AsignacionesMaterial => Set<AsignacionMaterial>();
    public DbSet<TareaProduccion> TareasProduccion => Set<TareaProduccion>();
    public DbSet<SesionTrabajo> SesionesTrabajo => Set<SesionTrabajo>();
    public DbSet<ConfiguracionCapacidad> ConfiguracionesCapacidad => Set<ConfiguracionCapacidad>();
    public DbSet<DisponibilidadEtapa> DisponibilidadesEtapa => Set<DisponibilidadEtapa>();
    public DbSet<PlanProduccion> PlanesProduccion => Set<PlanProduccion>();
    public DbSet<PlanPrenda> PlanPrendas => Set<PlanPrenda>();
    public DbSet<BloquePlanificado> BloquesPlanificados => Set<BloquePlanificado>();
    public DbSet<PlantillaMensaje> PlantillasMensaje => Set<PlantillaMensaje>();
    public DbSet<EventoNotificacion> EventosNotificacion => Set<EventoNotificacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WardrobeDbContext).Assembly);
    }
}