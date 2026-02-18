namespace SistemaVentas.Web.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        
        public string Nombre { get; set; } // Nombre completo (Ej: "Juan Perez")
        
        public string User { get; set; }   // El usuario para loguearse (Ej: "jperez")
        
        public string Pass { get; set; }   // La contraseña (en la BD se llama Pass)
        
        public string Rol { get; set; }    // "Administrador" o "Cliente"
    }
}