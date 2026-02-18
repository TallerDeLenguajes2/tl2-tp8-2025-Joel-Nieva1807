using System.ComponentModel.DataAnnotations;

namespace SistemaVentas.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // Esta propiedad sirve para mostrar "Credenciales inválidas" en la vista
        public string? ErrorMessage { get; set; }
    }
}