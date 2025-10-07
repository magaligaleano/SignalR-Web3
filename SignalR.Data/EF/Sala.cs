namespace SignalR.Data.EF;

/// <summary>
/// Representa una sala de chat
/// </summary>
public partial class Sala
{
    /// <summary>
    /// Identificador único de la sala
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la sala
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Descripción de la sala
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Fecha de creación de la sala
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Indica si la sala está activa
    /// </summary>
    public bool Activa { get; set; }

    /// <summary>
    /// Indica si la sala es pública o privada
    /// </summary>
    public bool EsPublica { get; set; }

    /// <summary>
    /// Máximo número de usuarios permitidos en la sala
    /// </summary>
    public int MaximoUsuarios { get; set; }

    /// <summary>
    /// ID del usuario creador de la sala
    /// </summary>
    public int UsuarioCreadorId { get; set; }

    /// <summary>
    /// Navegación: Usuario creador de la sala
    /// </summary>
    public virtual Usuario UsuarioCreador { get; set; } = null!;

    /// <summary>
    /// Navegación: Mensajes de la sala
    /// </summary>
    public virtual ICollection<Mensaje> Mensajes { get; set; } = new List<Mensaje>();

    /// <summary>
    /// Navegación: Relaciones usuario-sala
    /// </summary>
    public virtual ICollection<SalaUsuario> SalaUsuarios { get; set; } = new List<SalaUsuario>();
}
