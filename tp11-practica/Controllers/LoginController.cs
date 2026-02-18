using Microsoft.AspNetCore.Mvc;
using SistemaVentas.Web.Interfaces; // Para IAuthenticationService
using SistemaVentas.Web.ViewModels;
using SQLitePCL; // Para LoginViewModel

namespace SistemaVentas.Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<LoginController> _logger; // 1. Campo Logger

        // INYECCIÓN DE DEPENDENCIAS
        // El sistema nos da el servicio de autenticación listo para usar
        // 2. Inyectar Logger en el constructor
        public LoginController(IAuthenticationService authenticationService, ILogger<LoginController> logger)
        {
            _authenticationService = authenticationService;
            _logger = logger;
        }

        // [HttpGet] Muestra la pantalla de login vacía
        public IActionResult Index()
        {
            try
            {
                return View(new LoginViewModel());
            }
            catch (Exception ex)
            {
                string mensaje = $"Error inesperado en index/LoginController {ex.Message}\n";

                // REQUISITO: Loguear error completo
                _logger.LogError(mensaje);

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");

            }

        }

        // [HttpPost] Recibe los datos del formulario y procesa el ingreso
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            try
            {
                // 1. Validamos que los campos no estén vacíos
                // (Aunque el ViewModel ya tiene [Required], validamos por seguridad manual como pide el TP)
                if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
                {
                    model.ErrorMessage = "Debe ingresar usuario y contraseña.";
                    return View("Index", model);
                }

                // 2. Intentamos loguear usando el servicio
                bool loginExitoso = _authenticationService.Login(model.Username, model.Password);

                if (loginExitoso)
                {
                    // Si salió bien, vamos al Home
                    _logger.LogInformation($"El usuario {model.Username} ingresó correctamente.");// REQUISITO TP 11: Log de Éxito
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Si salió mal, volvemos al login con un mensaje de error
                    model.ErrorMessage = "Usuario o contraseña incorrectos.";

                    // REQUISITO TP 11: Log de Fallo (Warning)
                    _logger.LogWarning($"Intento de acceso inválido. Usuario: {model.Username} - Clave ingresada: {model.Password}");

                    ViewBag.Error = "Credenciales incorrectas";
                    return View("Index", model);
                }

            }
            catch (Exception ex)
            {
                // REQUISITO TP 11: Log de Error en catch
                _logger.LogError(ex.ToString());
                return View("Index");
            }

        }

        // [HttpGet] Cierra sesión
        public IActionResult Logout()
        {
            _authenticationService.Logout();

            // Redirigimos al Login nuevamente
            return RedirectToAction("Index", "Login");
        }
    }
}


/* [HttpPost]
public IActionResult Login(LoginViewModel model)
{
    try
    {
        // 1. Validamos vacíos
        if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
        {
            model.ErrorMessage = "Debe ingresar usuario y contraseña.";
            return View("Index", model);
        }

        // 2. Intentamos loguear
        bool loginExitoso = _authenticationService.Login(model.Username, model.Password);

        if (loginExitoso)
        {
            // Log de Éxito (Information)
            _logger.LogInformation($"El usuario {model.Username} ingresó correctamente.");
            return RedirectToAction("Index", "Home");
        }
        else
        {
            // Log de Fallo (Warning) con datos sensibles (solo porque lo pide el TP)
            _logger.LogWarning($"Intento de acceso inválido. Usuario: {model.Username} - Clave: {model.Password}");

            // Mensaje para la vista
            model.ErrorMessage = "Usuario o contraseña incorrectos.";
            return View("Index", model);
        }

    }
    catch (Exception ex)
    {
        // Log de Error Técnico
        _logger.LogError(ex.ToString());
        
        // Mensaje genérico para el usuario (no le mostramos el error técnico)
        model.ErrorMessage = "Ocurrió un error inesperado al intentar ingresar.";
        return View("Index", model);
    }
} */