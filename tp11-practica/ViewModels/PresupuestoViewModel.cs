using System.ComponentModel.DataAnnotations;
using EspacioPresupuestoDetalle;
using SistemaVentas.Web.Validations; // <--- IMPORTANTE: Importar tu carpeta nueva

namespace SistemaVentas.Web.ViewModels
{
    public class PresupuestoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Nombre o Email del Destinatario")]
        [Required(ErrorMessage = "El nombre o email es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre es demasiado largo.")] // Agregué esto por seguridad
        public string NombreDestinatario { get; set; }

        [Display(Name = "Fecha de Creación")]
        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)] // Importante: Esto le dice al navegador que renderice un calendario
        [NoFuturo(ErrorMessage = "¡No puedes crear presupuestos en el futuro!")] // <--- ¡AQUÍ ESTÁ!
        public DateOnly FechaCreacion { get; set; }

        // --- PROPIEDADES NUEVAS DE SOLO LECTURA (PARA EL DELETE) ---
    [Display(Name = "Cantidad de Productos")]
    public int CantidadProductos { get; set; }

    [Display(Name = "Monto Total (sin IVA)")]
    public int MontoTotal { get; set; }
    

    [Display(Name = "Monto Total (c/IVA)")]
    public double MontoTotalConIVA { get; set; }

    public List<PresupuestoDetalle> Detalle { get; set; } = new List<PresupuestoDetalle>();
    }
}