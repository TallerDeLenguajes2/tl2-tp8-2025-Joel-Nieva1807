using EspacioPresupuestos;
using EspacioProductos;
namespace EspacioPresupuestoDetalle;

public class PresupuestoDetalle
{
    public int idPresupuesto { get; set; }
    public int idProducto { get; set; }
    public int Cantidad { get; set; }
    public Productos producto { get; set; }
}