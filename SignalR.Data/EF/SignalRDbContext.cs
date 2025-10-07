using Microsoft.EntityFrameworkCore;

namespace SignalR.Data.EF;

/// <summary>
/// Contexto de base de datos para SignalR
/// </summary>
public partial class SignalRDbContext : DbContext
{
    public SignalRDbContext()
    {
    }

    public SignalRDbContext(DbContextOptions<SignalRDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<Sala> Salas { get; set; }
    public virtual DbSet<Mensaje> Mensajes { get; set; }
    public virtual DbSet<TipoMensaje> TipoMensajes { get; set; }
    public virtual DbSet<SalaUsuario> SalaUsuarios { get; set; }
    public virtual DbSet<RolSala> RolSalas { get; set; }
    public virtual DbSet<SesionUsuario> SesionUsuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración de Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.Activo)
                .HasDefaultValue(true);

            entity.Property(e => e.UltimaConexion)
                .HasColumnType("datetime");

            // Índices únicos
            entity.HasIndex(e => e.NombreUsuario).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configuración de Sala
        modelBuilder.Entity<Sala>(entity =>
        {
            entity.ToTable("Sala");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.Activa)
                .HasDefaultValue(true);

            entity.Property(e => e.EsPublica)
                .HasDefaultValue(true);

            entity.Property(e => e.MaximoUsuarios)
                .HasDefaultValue(50);

            // Relación con Usuario (creador)
            entity.HasOne(d => d.UsuarioCreador)
                .WithMany(p => p.SalasCreadas)
                .HasForeignKey(d => d.UsuarioCreadorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Sala_Usuario_Creador");
        });

        // Configuración de TipoMensaje
        modelBuilder.Entity<TipoMensaje>(entity =>
        {
            entity.ToTable("TipoMensaje");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200);
        });

        // Configuración de Mensaje
        modelBuilder.Entity<Mensaje>(entity =>
        {
            entity.ToTable("Mensaje");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Contenido)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(e => e.FechaEnvio)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.Editado)
                .HasDefaultValue(false);

            entity.Property(e => e.FechaEdicion)
                .HasColumnType("datetime");

            // Relación con Usuario
            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.Mensajes)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Mensaje_Usuario");

            // Relación con Sala
            entity.HasOne(d => d.Sala)
                .WithMany(p => p.Mensajes)
                .HasForeignKey(d => d.SalaId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Mensaje_Sala");

            // Relación con TipoMensaje
            entity.HasOne(d => d.TipoMensaje)
                .WithMany(p => p.Mensajes)
                .HasForeignKey(d => d.TipoMensajeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Mensaje_TipoMensaje");
        });

        // Configuración de RolSala
        modelBuilder.Entity<RolSala>(entity =>
        {
            entity.ToTable("RolSala");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200);
        });

        // Configuración de SalaUsuario
        modelBuilder.Entity<SalaUsuario>(entity =>
        {
            entity.ToTable("SalaUsuario");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.FechaSalida)
                .HasColumnType("datetime");

            entity.Property(e => e.Activo)
                .HasDefaultValue(true);

            entity.Property(e => e.Conectado)
                .HasDefaultValue(false);

            // Relación con Sala
            entity.HasOne(d => d.Sala)
                .WithMany(p => p.SalaUsuarios)
                .HasForeignKey(d => d.SalaId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SalaUsuario_Sala");

            // Relación con Usuario
            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.SalaUsuarios)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SalaUsuario_Usuario");

            // Relación con RolSala
            entity.HasOne(d => d.RolSala)
                .WithMany(p => p.SalaUsuarios)
                .HasForeignKey(d => d.RolSalaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalaUsuario_RolSala");

            // Índice único para evitar duplicados
            entity.HasIndex(e => new { e.SalaId, e.UsuarioId })
                .IsUnique()
                .HasDatabaseName("IX_SalaUsuario_Unique");
        });

        // Configuración de SesionUsuario
        modelBuilder.Entity<SesionUsuario>(entity =>
        {
            entity.ToTable("SesionUsuario");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ConnectionId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.FechaInicio)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.FechaFin)
                .HasColumnType("datetime");

            entity.Property(e => e.Activa)
                .HasDefaultValue(true);

            // Relación con Usuario
            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.Sesiones)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SesionUsuario_Usuario");

            // Índice en ConnectionId
            entity.HasIndex(e => e.ConnectionId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
