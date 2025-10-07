using SignalR.Data.EF;
using SignalR.Data.UnitOfWork;

namespace SignalR.Logica;

/// <summary>
/// Implementación simple de la lógica de chat con datos en memoria
/// </summary>
public class ChatLogica : IChatLogica
{
    private static readonly List<Usuario> _usuarios = new();
    private static readonly List<Sala> _salas = new();
    private static readonly List<Mensaje> _mensajes = new();
    private static int _nextUsuarioId = 1;
    private static int _nextSalaId = 1;
    private static int _nextMensajeId = 1;

    static ChatLogica()
    {
        InicializarDatosPrueba();
    }

    public async Task<List<Usuario>> ObtenerUsuariosActivosAsync()
    {
        await Task.Delay(1);
        return _usuarios.Where(u => u.Activo).ToList();
    }

    public async Task<Usuario?> ObtenerUsuarioPorIdAsync(int id)
    {
        await Task.Delay(1);
        return _usuarios.FirstOrDefault(u => u.Id == id);
    }

    public async Task<Usuario?> ValidarCredencialesAsync(string nombreUsuario, string password)
    {
        await Task.Delay(1);
        
        var usuario = _usuarios.FirstOrDefault(u => 
            (u.NombreUsuario.Equals(nombreUsuario, StringComparison.OrdinalIgnoreCase) ||
             u.Email.Equals(nombreUsuario, StringComparison.OrdinalIgnoreCase)) &&
            u.Activo);

        if (usuario != null && VerifyPassword(password, usuario.Password))
        {
            return usuario;
        }

        return null;
    }

    public async Task<Usuario> RegistrarUsuarioAsync(Usuario usuario)
    {
        await Task.Delay(1);
        
        usuario.Id = _nextUsuarioId++;
        usuario.FechaRegistro = DateTime.Now;
        usuario.Password = HashPassword(usuario.Password);
        usuario.Activo = true;
        
        _usuarios.Add(usuario);
        return usuario;
    }

    public async Task<List<Sala>> ObtenerSalasPublicasAsync()
    {
        await Task.Delay(1);
        return _salas.Where(s => s.Activa && s.EsPublica).ToList();
    }

    public async Task<Sala?> ObtenerSalaPorIdAsync(int id)
    {
        await Task.Delay(1);
        return _salas.FirstOrDefault(s => s.Id == id && s.Activa);
    }

    public async Task<Sala> CrearSalaAsync(Sala sala)
    {
        await Task.Delay(1);
        
        sala.Id = _nextSalaId++;
        sala.FechaCreacion = DateTime.Now;
        sala.Activa = true;
        
        _salas.Add(sala);
        return sala;
    }

    public async Task<List<Mensaje>> ObtenerMensajesDeSalaAsync(int salaId, int cantidad = 50)
    {
        await Task.Delay(1);
        
        return _mensajes
            .Where(m => m.SalaId == salaId)
            .OrderByDescending(m => m.FechaEnvio)
            .Take(cantidad)
            .OrderBy(m => m.FechaEnvio)
            .ToList();
    }

    public async Task<Mensaje> EnviarMensajeAsync(Mensaje mensaje)
    {
        await Task.Delay(1);
        
        mensaje.Id = _nextMensajeId++;
        mensaje.FechaEnvio = DateTime.Now;
        mensaje.TipoMensajeId = 1; // Texto por defecto
        
        _mensajes.Add(mensaje);
        return mensaje;
    }

    public async Task<bool> AgregarUsuarioASalaAsync(int salaId, int usuarioId, int rolId = 1)
    {
        await Task.Delay(1);
        return true; // Simplificado para la base
    }

    public async Task ActualizarUltimaConexionAsync(int usuarioId)
    {
        await Task.Delay(1);
        
        var usuario = _usuarios.FirstOrDefault(u => u.Id == usuarioId);
        if (usuario != null)
        {
            usuario.UltimaConexion = DateTime.Now;
        }
    }

    private static void InicializarDatosPrueba()
    {
        // Usuarios de prueba
        _usuarios.AddRange(new[]
        {
            new Usuario
            {
                Id = _nextUsuarioId++,
                NombreUsuario = "admin",
                Email = "admin@app.com",
                Password = HashPassword("admin123"),
                NombreCompleto = "Administrador",
                FechaRegistro = DateTime.Now.AddDays(-30),
                Activo = true
            },
            new Usuario
            {
                Id = _nextUsuarioId++,
                NombreUsuario = "demo",
                Email = "demo@app.com",
                Password = HashPassword("demo123"),
                NombreCompleto = "Usuario Demo",
                FechaRegistro = DateTime.Now.AddDays(-15),
                Activo = true
            }
        });

        // Salas de prueba
        _salas.AddRange(new[]
        {
            new Sala
            {
                Id = _nextSalaId++,
                Nombre = "Sala General",
                Descripcion = "Sala pública general",
                FechaCreacion = DateTime.Now.AddDays(-20),
                Activa = true,
                EsPublica = true,
                MaximoUsuarios = 50,
                UsuarioCreadorId = 1
            }
        });

        // Mensaje de bienvenida
        _mensajes.Add(new Mensaje
        {
            Id = _nextMensajeId++,
            Contenido = "¡Bienvenidos! Esta es una aplicación base con SignalR.",
            FechaEnvio = DateTime.Now.AddHours(-1),
            TipoMensajeId = 1,
            UsuarioId = 1,
            SalaId = 1
        });
    }

    private static string HashPassword(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password + "salt"));
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
