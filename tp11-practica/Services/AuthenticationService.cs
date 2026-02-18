using SistemaVentas.Web.Interfaces;
using SistemaVentas.Web.Models; // Necesario para ver la clase Usuario
using Microsoft.AspNetCore.Http; // Necesario para IHttpContextAccessor

namespace SistemaVentas.Web.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor; //es la herramienta que te permite "tocar" la sesión del usuario actual desde una clase C# normal, sin estar dentro de un Controlador

        // Inyección de dependencias en el Constructor
        public AuthenticationService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        // 1. LOGIN: Busca al usuario y si existe, guarda sus datos en la Sesión
        public bool Login(string username, string password)
        {
            // Buscamos el usuario en la BD usando el Repositorio
            Usuario? user = _userRepository.GetUser(username, password);

            // Si el usuario es nulo, significa que las credenciales son incorrectas
            if (user == null)
            {
                return false;
            }

            // Si llegamos aquí, el usuario existe. Obtenemos el contexto HTTP actual.
            var context = _httpContextAccessor.HttpContext;
            
            if (context != null)
            {
                // Guardamos los datos clave en la memoria del servidor (Sesión)
                context.Session.SetString("IsAuthenticated", "true");
                context.Session.SetString("User", user.User);        // Ej: jperez
                context.Session.SetString("UserNombre", user.Nombre); // Ej: Juan Perez
                context.Session.SetString("Rol", user.Rol);           // Ej: Administrador
            }

            return true;
        }

        // 2. LOGOUT: Borra todo rastro de la sesión
        public void Logout()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                context.Session.Clear(); // Limpia todas las variables de sesión
            }
        }

        // 3. IS AUTHENTICATED: Verifica si hay alguien logueado
        public bool IsAuthenticated()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return false;

            // Verificamos si existe la variable "IsAuthenticated" y si es "true"
            return context.Session.GetString("IsAuthenticated") == "true";
        }

        // 4. HAS ACCESS LEVEL: Verifica si el rol coincide
        public bool HasAccessLevel(string requiredAccessLevel)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return false;

            string? userRole = context.Session.GetString("Rol");
            
            // Comparamos el rol guardado en sesión con el rol requerido
            return userRole == requiredAccessLevel;
        }
    }
}