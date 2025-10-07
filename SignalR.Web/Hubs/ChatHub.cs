using Microsoft.AspNetCore.SignalR;
using SignalR.Data.EF;
using SignalR.Logica;

namespace SignalR.Web.Hubs;

/// <summary>
/// Hub de SignalR para comunicación en tiempo real del chat
/// </summary>
public class ChatHub : Hub
{
    private readonly IChatLogica _chatLogica;

    public ChatHub(IChatLogica chatLogica)
    {
        _chatLogica = chatLogica;
    }

    /// <summary>
    /// Se ejecuta cuando un usuario se conecta
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (usuarioId.HasValue)
        {
            var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
            if (usuario != null)
            {
                // Notificar a todos que el usuario se conectó
                await Clients.All.SendAsync("UsuarioConectado", new
                {
                    Id = usuario.Id,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto,
                    FechaConexion = DateTime.Now
                });

                await _chatLogica.ActualizarUltimaConexionAsync(usuarioId.Value);
            }
        }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Se ejecuta cuando un usuario se desconecta
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (usuarioId.HasValue)
        {
            var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
            if (usuario != null)
            {
                // Notificar a todos que el usuario se desconectó
                await Clients.All.SendAsync("UsuarioDesconectado", new
                {
                    Id = usuario.Id,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto,
                    FechaDesconexion = DateTime.Now
                });
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Unirse a una sala específica
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    public async Task JoinRoom(int salaId)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue) return;

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        var sala = await _chatLogica.ObtenerSalaPorIdAsync(salaId);

        if (usuario != null && sala != null)
        {
            var roomName = $"Sala_{salaId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

            // Notificar a la sala que el usuario se unió
            await Clients.Group(roomName).SendAsync("UsuarioUnioSala", new
            {
                Usuario = new
                {
                    Id = usuario.Id,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto
                },
                Sala = new
                {
                    Id = sala.Id,
                    Nombre = sala.Nombre
                },
                Fecha = DateTime.Now
            });
        }
    }

    /// <summary>
    /// Salir de una sala específica
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    public async Task LeaveRoom(int salaId)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue) return;

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        var sala = await _chatLogica.ObtenerSalaPorIdAsync(salaId);

        if (usuario != null && sala != null)
        {
            var roomName = $"Sala_{salaId}";
            
            // Notificar a la sala que el usuario salió
            await Clients.Group(roomName).SendAsync("UsuarioSalioSala", new
            {
                Usuario = new
                {
                    Id = usuario.Id,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto
                },
                Sala = new
                {
                    Id = sala.Id,
                    Nombre = sala.Nombre
                },
                Fecha = DateTime.Now
            });

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
        }
    }

    /// <summary>
    /// Enviar mensaje a una sala
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    /// <param name="contenido">Contenido del mensaje</param>
    public async Task SendMessage(int salaId, string contenido)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue || string.IsNullOrWhiteSpace(contenido)) return;

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        if (usuario == null) return;

        // Crear y guardar el mensaje
        var mensaje = new Mensaje
        {
            Contenido = contenido.Trim(),
            UsuarioId = usuarioId.Value,
            SalaId = salaId,
            TipoMensajeId = 1 // Texto
        };

        var mensajeGuardado = await _chatLogica.EnviarMensajeAsync(mensaje);

        // Enviar el mensaje a todos los usuarios de la sala
        var roomName = $"Sala_{salaId}";
        await Clients.Group(roomName).SendAsync("ReceiveMessage", new
        {
            Id = mensajeGuardado.Id,
            Contenido = mensajeGuardado.Contenido,
            FechaEnvio = mensajeGuardado.FechaEnvio,
            Tipo = "Texto",
            Usuario = new
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto
            },
            SalaId = salaId
        });
    }

    /// <summary>
    /// Notificar que el usuario está escribiendo
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    public async Task UserTyping(int salaId)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue) return;

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        if (usuario == null) return;

        var roomName = $"Sala_{salaId}";
        await Clients.OthersInGroup(roomName).SendAsync("UserTyping", new
        {
            Usuario = new
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto
            },
            SalaId = salaId
        });
    }

    /// <summary>
    /// Notificar que el usuario dejó de escribir
    /// </summary>
    /// <param name="salaId">ID de la sala</param>
    public async Task UserStoppedTyping(int salaId)
    {
        var usuarioId = Context.GetHttpContext()?.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue) return;

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        if (usuario == null) return;

        var roomName = $"Sala_{salaId}";
        await Clients.OthersInGroup(roomName).SendAsync("UserStoppedTyping", new
        {
            Usuario = new
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto
            },
            SalaId = salaId
        });
    }
}
