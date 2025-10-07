using Microsoft.AspNetCore.Mvc;
using SignalR.Data.EF;
using SignalR.Logica;

namespace SignalR.Web.Controllers;

/// <summary>
/// Controlador de autenticación
/// </summary>
public class AuthController : Controller
{
    private readonly IChatLogica _chatLogica;

    public AuthController(IChatLogica chatLogica)
    {
        _chatLogica = chatLogica;
    }

    /// <summary>
    /// Página de login
    /// </summary>
    [HttpGet]
    public IActionResult Login()
    {
        // Si ya está logueado, redirigir al inicio
        if (HttpContext.Session.GetInt32("UsuarioId").HasValue)
        {
            return RedirectToAction("Bienvenido", "Inicio");
        }

        return View();
    }

    /// <summary>
    /// Procesar login
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Login(string nombreUsuario, string password)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Por favor ingrese usuario y contraseña";
            return View();
        }

        var usuario = await _chatLogica.ValidarCredencialesAsync(nombreUsuario, password);
        
        if (usuario != null)
        {
            // Guardar en sesión
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetString("NombreCompleto", usuario.NombreCompleto);

            await _chatLogica.ActualizarUltimaConexionAsync(usuario.Id);

            TempData["Success"] = $"¡Bienvenido, {usuario.NombreCompleto}!";
            return RedirectToAction("Bienvenido", "Inicio");
        }

        ViewBag.Error = "Credenciales inválidas";
        return View();
    }

    /// <summary>
    /// Página de registro
    /// </summary>
    [HttpGet]
    public IActionResult Registro()
    {
        // Si ya está logueado, redirigir al inicio
        if (HttpContext.Session.GetInt32("UsuarioId").HasValue)
        {
            return RedirectToAction("Bienvenido", "Inicio");
        }

        return View();
    }

    /// <summary>
    /// Procesar registro
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Registro(Usuario usuario, string confirmPassword)
    {
        if (!ModelState.IsValid)
        {
            return View(usuario);
        }

        if (usuario.Password != confirmPassword)
        {
            ViewBag.Error = "Las contraseñas no coinciden";
            return View(usuario);
        }

        try
        {
            var nuevoUsuario = await _chatLogica.RegistrarUsuarioAsync(usuario);
            
            // Auto-login después del registro
            HttpContext.Session.SetInt32("UsuarioId", nuevoUsuario.Id);
            HttpContext.Session.SetString("NombreUsuario", nuevoUsuario.NombreUsuario);
            HttpContext.Session.SetString("NombreCompleto", nuevoUsuario.NombreCompleto);

            TempData["Success"] = $"¡Registro exitoso! Bienvenido, {nuevoUsuario.NombreCompleto}!";
            return RedirectToAction("Bienvenido", "Inicio");
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Error al registrar usuario: " + ex.Message;
            return View(usuario);
        }
    }

    /// <summary>
    /// Cerrar sesión
    /// </summary>
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Info"] = "Sesión cerrada correctamente";
        return RedirectToAction("Login");
    }
}
