using System.ComponentModel.DataAnnotations;

namespace SignalR.Data.EF;

/// <summary>
/// Representa un usuario del sistema de chat en tiempo real
/// </summary>
public partial class Usuario
{
    /// <summary>
    /// Identificador único del usuario
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre de usuario para login
    /// </summary>
    public string NombreUsuario { get; set; } = null!;

    /// <summary>
    /// Email del usuario
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Contraseña del usuario (hash)
    /// </summary>
    public string Password { get; set; } = null!;

    /// <summary>
    /// Nombre completo del usuario
    /// </summary>
    public string NombreCompleto { get; set; } = null!;

    /// <summary>
    /// Fecha de registro del usuario
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Indica si el usuario está activo
    /// </summary>
    public bool Activo { get; set; }

    /// <summary>
    /// Fecha de última conexión
    /// </summary>
    public DateTime? UltimaConexion { get; set; }

    /// <summary>
    /// Navegación: Mensajes enviados por el usuario
    /// </summary>
    public virtual ICollection<Mensaje> Mensajes { get; set; } = new List<Mensaje>();

    /// <summary>
    /// Navegación: Salas creadas por el usuario
    /// </summary>
    public virtual ICollection<Sala> SalasCreadas { get; set; } = new List<Sala>();

    /// <summary>
    /// Navegación: Relaciones usuario-sala
    /// </summary>
    public virtual ICollection<SalaUsuario> SalaUsuarios { get; set; } = new List<SalaUsuario>();

    /// <summary>
    /// Navegación: Sesiones del usuario
    /// </summary>
    public virtual ICollection<SesionUsuario> Sesiones { get; set; } = new List<SesionUsuario>();
}
