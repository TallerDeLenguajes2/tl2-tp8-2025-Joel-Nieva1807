namespace EspacioPresupuestoViewModel;

using System.ComponentModel.DataAnnotations;

public class PresupuestoCreateViewModel
{
    // No incluimos ID (se genera en BD). Si querés editar, hacés otro ViewModel con Id.
    [Display(Name = "Nombre o Email del Destinatario")]
    [Required(ErrorMessage = "El destinatario es obligatorio")]
    [StringLength(100, ErrorMessage = "Máx. 100 caracteres")]
    public string NombreDestinatario { get; set; }

    [Display(Name = "Fecha de Creación")]
    [Required(ErrorMessage = "La fecha es obligatoria")]
    [DataType(DataType.Date)]
    public DateTime FechaCreacion { get; set; } // usar DateTime en VM evita problemas de binding
}
