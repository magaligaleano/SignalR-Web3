using Microsoft.AspNetCore.Mvc;
using SignalR.Logica;

namespace SignalR.Web.Controllers;

/// <summary>
/// Controlador de inicio de la aplicación SignalR
/// </summary>
public class InicioController : Controller
{
    private readonly IChatLogica _chatLogica;

    public InicioController(IChatLogica chatLogica)
    {
        _chatLogica = chatLogica;
    }

    /// <summary>
    /// Página de bienvenida
    /// </summary>
    public async Task<IActionResult> Bienvenido()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        
        if (usuarioId.HasValue)
        {
            var usuario = await _chatLogica.ObtenerUsuarioPorIdAsync(usuarioId.Value);
            ViewBag.Usuario = usuario;
        }

        var salasPublicas = await _chatLogica.ObtenerSalasPublicasAsync();
        var usuariosActivos = await _chatLogica.ObtenerUsuariosActivosAsync();

        ViewBag.SalasPublicas = salasPublicas;
        ViewBag.TotalUsuarios = usuariosActivos.Count;
        ViewBag.TotalSalas = salasPublicas.Count;

        return View();
    }
}
