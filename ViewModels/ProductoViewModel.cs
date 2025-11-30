namespace EspacioProductoViewModel;
using System.ComponentModel.DataAnnotations;

public class ProductoViewModel
{
    public int IdProducto { get; set; } // oculto en create, usado en edit

    [Display(Name = "Descripción del Producto")] 
    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(100, ErrorMessage = "Máx. 100 caracteres")]
    public string Descripcion { get; set; }


    [Display(Name = "Precio Unitario")] 
    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public int Precio { get; set; }
}
