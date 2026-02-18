using SistemaVentas.Web.Models; // Necesario para reconocer la clase 'Usuario'

namespace SistemaVentas.Web.Interfaces
{
    public interface IUserRepository
    {
        // Retorna el objeto Usuario si las credenciales son válidas, sino null.
        Usuario GetUser(string username, string password);
    }
}