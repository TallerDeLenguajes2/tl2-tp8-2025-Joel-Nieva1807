using EspacioPresupuestoDetalle;

namespace EspacioPresupuestos;

public class Presupuestos
{
    public int IdPresupuesto { get; set; }
    public string NombreDestinatario { get; set; }
    public DateOnly FechaCreacion { get; set; }
    public List<PresupuestoDetalle> Detalle { get; set; }



    public int MontoPresupuesto()
    {
        int total = 0;

        if (Detalle != null)
        {
            foreach (var d in Detalle)
            {
                if (d.producto != null)
                {
                    total += d.Cantidad * d.producto.Precio;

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

        if (Detalle != null)
        {
            foreach (var d in Detalle)
            {

                cantidadTotal += d.Cantidad;

            }
        }
        return cantidadTotal;
    }
}