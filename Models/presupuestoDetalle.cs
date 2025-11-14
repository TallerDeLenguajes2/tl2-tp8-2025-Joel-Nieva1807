using EspacioPresupuestos;
using EspacioProductos;
namespace EspacioPresupuestoDetalle;

public class PresupuestoDetalle
{
    public int idPresupuesto { get; set; }
    public int idProducto { get; set; }
    public int cantidad { get; set; }
    public Productos producto { get; set; }
}