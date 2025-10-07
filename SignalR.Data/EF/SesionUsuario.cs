namespace SignalR.Data.EF;

/// <summary>
/// Representa una sesión activa de usuario
/// </summary>
public partial class SesionUsuario
{
    /// <summary>
    /// Identificador único de la sesión
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID de conexión de SignalR
    /// </summary>
    public string ConnectionId { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio de la sesión
    /// </summary>
    public DateTime FechaInicio { get; set; }

    /// <summary>
    /// Fecha de fin de la sesión
    /// </summary>
    public DateTime? FechaFin { get; set; }

    /// <summary>
    /// Indica si la sesión está activa
    /// </summary>
    public bool Activa { get; set; }

    /// <summary>
    /// ID del usuario propietario de la sesión
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Navegación: Usuario propietario de la sesión
    /// </summary>
    public virtual Usuario Usuario { get; set; } = null!;
}
