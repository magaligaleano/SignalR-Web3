namespace SignalR.Data.EF;

/// <summary>
/// Representa los roles disponibles para usuarios en salas
/// </summary>
public partial class RolSala
{
    /// <summary>
    /// Identificador único del rol
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del rol
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Descripción del rol
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Navegación: Relaciones sala-usuario con este rol
    /// </summary>
    public virtual ICollection<SalaUsuario> SalaUsuarios { get; set; } = new List<SalaUsuario>();
}
