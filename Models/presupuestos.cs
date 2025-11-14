using EspacioPresupuestoDetalle;

namespace EspacioPresupuestos;

public class Presupuestos
{
    public int IdPresupuesto { get; set; }
    public string nombreDestinatario { get; set; }
    public DateOnly FechaCreacion { get; set; }
    public List<PresupuestoDetalle> detalle { get; set; }



    public int MontoPresupuesto()
    {
        int total = 0;

        if (detalle != null)
        {
            foreach (var d in detalle)
            {
                if (d.producto != null)
                {
                    total += d.cantidad * d.producto.precio;

                }
            }
        }
        return total;
    }

    public float MontoPresupuestoConIva()//considerar iva 21
    {
        return (float)(MontoPresupuesto() * 1.21);
    }

    public int CantidadProductos() //contar total de productos (sumador de todas las cantidades del detalle)
    {
        int cantidadTotal = 0;

        if (detalle != null)
        {
            foreach (var d in detalle)
            {

                cantidadTotal += d.cantidad;

            }
        }
        return cantidadTotal;
    }
}