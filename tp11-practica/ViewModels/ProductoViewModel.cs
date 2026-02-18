using System.ComponentModel.DataAnnotations;

namespace SistemaVentas.Web.ViewModels
{
    public class ProductoViewModel
    {
        public int IdProducto { get; set; }//en la vista lo paso oculto (hidden)

        [Display(Name = "Descripción del Producto")]
        [Required(ErrorMessage = "¡Hey! El nombre del producto es obligatorio.")] // 1. Obligatorio
        [StringLength(250, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 3 y 250 letras.")] // 2. Mínimo y Máximo juntos
        public string Descripcion { get; set; }

        [Display(Name = "Precio Unitario")]
        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(1, 1000000, ErrorMessage = "El precio debe ser mayor a 0 y razonable.")] // 3. Rango lógico
        [RegularExpression(@"^\d+$", ErrorMessage = "Solo se permiten números enteros.")] //Traducción: "Desde el principio hasta el fin, lo que escribas debe ser únicamente dígitos numéricos"
        public int Precio { get; set; } 
        
    }
}