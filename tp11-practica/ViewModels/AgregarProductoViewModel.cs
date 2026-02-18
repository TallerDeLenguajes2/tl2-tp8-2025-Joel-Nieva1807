using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaVentas.Web.ViewModels
{
    public class AgregarProductoViewModel
    {
        // 1. Datos de Referencia (Contexto)
        [Required]
        public int IdPresupuesto { get; set; }

        // Agregamos esto para mostrar un título amigable en la vista (Ej: "Presupuesto para Juan")
        // No necesita validación porque es solo de lectura para la vista.
        public string? NombrePresupuesto { get; set; } 

        // 2. Datos del Formulario
        [Display(Name = "Producto")]
        [Required(ErrorMessage = "Debe seleccionar un producto.")] // ¡Agregado!
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido.")] // ¡Agregado! Evita el ID 0
        public int IdProducto { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")] // Limite superior sensato
        public int Cantidad { get; set; } = 1; // Valor por defecto

        // 3. Datos para la Interfaz (Dropdown)
        // Lo hacemos nullable (?) porque al recibir el POST, esto vendrá nulo y no queremos que la validación falle por esto.
        public SelectList? ListaProductos { get; set; }
    }
}