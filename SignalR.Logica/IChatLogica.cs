using SignalR.Data.EF;

namespace SignalR.Logica;

/// <summary>
/// Interface para la lógica de chat con SignalR
/// </summary>
public interface IChatLogica
{
    /// <summary>
    /// Obtiene todos los usuarios activos
    /// </summary>
    /// <returns>Lista de usuarios activos</returns>
    Task<List<Usuario>> ObtenerUsuariosActivosAsync();

    /// <summary>
    /// Obtiene un usuario por su ID
    /// </summary>
    /// <param name="id">ID del usuario</param>
    /// <returns>Usuario encontrado o null</returns>
    Task<Usuario?> ObtenerUsuarioPorIdAsync(int id);

    /// <summary>
    /// Valida las credenciales de un usuario
    /// </summary>
    /// <param name="nombreUsuario">Nombre de usuario o email</param>
    /// <param name="password">Contraseña</param>
    /// <returns>Usuario si las credenciales son válidas, null en caso contrario</returns>
    Task<Usuario?> ValidarCredencialesAsync(string nombreUsuario, string password);

    /// <summary>
    /// Registra un nuevo usuario
    /// </summary>
    /// <param name="usuario">Datos del usuario a registrar</param>
    /// <returns>Usuario registrado</returns>
    Task<Usuario> RegistrarUsuarioAsync(Usuario usuario);

    /// <summary>
    /// Obtiene todas las salas públicas activas
    /// </summary>
    /// <returns>Lista de salas públicas</returns>
    Task<List<Sala>> ObtenerSalasPublicasAsync();

    /// <summary>
    /// Obtiene una sala por su ID
    /// </summary>
    /// <param name="id">ID de la sala</param>
    /// <returns>Sala encontrada o null</returns>
    Task<Sala?> ObtenerSalaPorIdAsync(int id);

    /// <summary>
    /// Crea una nueva sala
    /// </summary>
    /// <param name="sala">Datos de la sala a crear</param>
    /// <returns>Sala creada</returns>
    Task<Sala> CrearSalaAsync(Sala sala);

    /// <summary>
    /// Obtiene los mensajes de una sala
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    /// <param name="cantidad">Cantidad de mensajes a obtener</param>
    /// <returns>Lista de mensajes</returns>
    Task<List<Mensaje>> ObtenerMensajesDeSalaAsync(int salaId, int cantidad = 50);

    /// <summary>
    /// Envía un nuevo mensaje
    /// </summary>
    /// <param name="mensaje">Datos del mensaje a enviar</param>
    /// <returns>Mensaje enviado</returns>
    Task<Mensaje> EnviarMensajeAsync(Mensaje mensaje);

    /// <summary>
    /// Agrega un usuario a una sala
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    /// <param name="usuarioId">ID del usuario</param>
    /// <param name="rolId">ID del rol del usuario en la sala</param>
    /// <returns>True si se agregó correctamente</returns>
    Task<bool> AgregarUsuarioASalaAsync(int salaId, int usuarioId, int rolId = 1);

    /// <summary>
    /// Actualiza la última conexión del usuario
    /// </summary>
    /// <param name="usuarioId">ID del usuario</param>
    /// <returns>Task</returns>
    Task ActualizarUltimaConexionAsync(int usuarioId);
}
