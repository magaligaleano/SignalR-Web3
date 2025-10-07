using Microsoft.AspNetCore.Mvc;
using SignalR.Data.EF;
using SignalR.Logica;

namespace SignalR.Web.Controllers;

/// <summary>
/// Controlador para funcionalidades de chat
/// </summary>
public class ChatController : Controller
{
    private readonly IChatLogica _chatLogica;

    public ChatController(IChatLogica chatLogica)
    {
        _chatLogica = chatLogica;
    }

    /// <summary>
    /// Vista principal del chat
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        
        if (!usuarioId.HasValue)
        {
            return RedirectToAction("Login", "Auth");
        }

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        var salasPublicas = await _chatLogica.ObtenerSalasPublicasAsync();

        ViewBag.Usuario = usuario;
        ViewBag.SalasPublicas = salasPublicas;

        return View();
    }

    /// <summary>
    /// Vista de una sala específica
    /// </summary>
    /// <param name="id">ID de la sala</param>
    public async Task<IActionResult> Sala(int id)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        
        if (!usuarioId.HasValue)
        {
            return RedirectToAction("Login", "Auth");
        }

        var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
        var sala = await _chatLogica.ObtenerSalaPorIdAsync(id);

        if (sala == null)
        {
            TempData["Error"] = "Sala no encontrada";
            return RedirectToAction("Index");
        }

        // Agregar usuario a la sala automáticamente
        await _chatLogica.AgregarUsuarioASalaAsync(id, usuarioId.Value);

        // Obtener mensajes recientes
        var mensajes = await _chatLogica.ObtenerMensajesDeSalaAsync(id, 50);

        ViewBag.Usuario = usuario;
        ViewBag.Sala = sala;
        ViewBag.Mensajes = mensajes;

        return View();
    }

    /// <summary>
    /// Crear nueva sala
    /// </summary>
    [HttpGet]
    public IActionResult CrearSala()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        
        if (!usuarioId.HasValue)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View();
    }

    /// <summary>
    /// Procesar creación de sala
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CrearSala(Sala sala)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        
        if (!usuarioId.HasValue)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(sala);
        }

        try
        {
            sala.UsuarioCreadorId = usuarioId.Value;
            var nuevaSala = await _chatLogica.CrearSalaAsync(sala);

            TempData["Success"] = $"Sala '{nuevaSala.Nombre}' creada exitosamente";
            return RedirectToAction("Sala", new { id = nuevaSala.Id });
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Error al crear la sala: " + ex.Message;
            return View(sala);
        }
    }
}
