namespace SistemaVentas.Web.Interfaces
{
    public interface IAuthenticationService
    {
        // Intenta loguear. Devuelve true si tuvo éxito.
        bool Login(string username, string password);
        
        // Cierra la sesión (borra cookies/sesión).
        void Logout();
        
        // Verifica si hay alguien logueado actualmente.
        bool IsAuthenticated();
        
        // Verifica si el usuario actual tiene el rol requerido (ej. "Administrador").
        bool HasAccessLevel(string requiredAccessLevel);
    }
}