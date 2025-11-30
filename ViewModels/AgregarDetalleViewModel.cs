namespace EspacioAgregarDetalleViewModel;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList 

public class AgregarDetalleViewModel
{
    [Required]
    public int IdPresupuesto { get; set; }

    [Required(ErrorMessage = "Seleccioná un producto")]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "La cantidad es obligatoria")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    // Para el dropdown en la vista (se llena desde el controller)
   public IEnumerable<SelectListItem> Productos { get; set; } //sirve para mostrar una lista desplegable
   //IEnumerable: Es una interfaz para recorrer elementos (como una lista) en modo solo lectura. Ideal para pasar datos a una vista.
   //SelectListItem: Representa cada ítem de un <select> HTML. Tiene Text (lo que se muestra) y Value (el valor enviado al backend).
   
}
