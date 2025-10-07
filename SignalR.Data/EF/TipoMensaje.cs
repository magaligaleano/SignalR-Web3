namespace SignalR.Data.EF;

/// <summary>
/// Representa los tipos de mensaje disponibles
/// </summary>
public partial class TipoMensaje
{
    /// <summary>
    /// Identificador único del tipo de mensaje
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del tipo de mensaje
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Descripción del tipo de mensaje
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Navegación: Mensajes de este tipo
    /// </summary>
    public virtual ICollection<Mensaje> Mensajes { get; set; } = new List<Mensaje>();
}
