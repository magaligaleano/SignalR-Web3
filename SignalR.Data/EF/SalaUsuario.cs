namespace SignalR.Data.EF;

/// <summary>
/// Representa la relación entre una sala y un usuario
/// </summary>
public partial class SalaUsuario
{
    /// <summary>
    /// Identificador único de la relación
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID de la sala
    /// </summary>
    public int SalaId { get; set; }

    /// <summary>
    /// ID del usuario
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Fecha de ingreso a la sala
    /// </summary>
    public DateTime FechaIngreso { get; set; }

    /// <summary>
    /// Fecha de salida de la sala (null si está activo)
    /// </summary>
    public DateTime? FechaSalida { get; set; }

    /// <summary>
    /// Rol del usuario en la sala
    /// </summary>
    public int RolSalaId { get; set; }

    /// <summary>
    /// Indica si el usuario está actualmente en la sala
    /// </summary>
    public bool Activo { get; set; }

    /// <summary>
    /// Indica si el usuario está conectado en tiempo real
    /// </summary>
    public bool Conectado { get; set; }

    /// <summary>
    /// Navegación: Sala
    /// </summary>
    public virtual Sala Sala { get; set; } = null!;

    /// <summary>
    /// Navegación: Usuario
    /// </summary>
    public virtual Usuario Usuario { get; set; } = null!;

    /// <summary>
    /// Navegación: Rol en la sala
    /// </summary>
    public virtual RolSala RolSala { get; set; } = null!;
}
