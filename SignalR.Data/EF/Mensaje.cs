namespace SignalR.Data.EF;

/// <summary>
/// Representa un mensaje en el chat
/// </summary>
public partial class Mensaje
{
    /// <summary>
    /// Identificador único del mensaje
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Contenido del mensaje
    /// </summary>
    public string Contenido { get; set; } = null!;

    /// <summary>
    /// Fecha y hora de envío del mensaje
    /// </summary>
    public DateTime FechaEnvio { get; set; }

    /// <summary>
    /// Tipo de mensaje (texto, imagen, archivo, etc.)
    /// </summary>
    public int TipoMensajeId { get; set; }

    /// <summary>
    /// Indica si el mensaje fue editado
    /// </summary>
    public bool Editado { get; set; }

    /// <summary>
    /// Fecha de edición del mensaje
    /// </summary>
    public DateTime? FechaEdicion { get; set; }

    /// <summary>
    /// ID del usuario que envió el mensaje
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// ID de la sala donde se envió el mensaje
    /// </summary>
    public int SalaId { get; set; }

    /// <summary>
    /// Navegación: Usuario que envió el mensaje
    /// </summary>
    public virtual Usuario Usuario { get; set; } = null!;

    /// <summary>
    /// Navegación: Sala donde se envió el mensaje
    /// </summary>
    public virtual Sala Sala { get; set; } = null!;

    /// <summary>
    /// Navegación: Tipo de mensaje
    /// </summary>
    public virtual TipoMensaje TipoMensaje { get; set; } = null!;
}
