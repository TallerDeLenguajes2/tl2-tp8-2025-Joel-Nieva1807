using EspacioPresupuestoDetalle;

namespace EspacioPresupuestos;

public class Presupuestos
{
    public int IdPresupuesto {get; set;}
    public string NombreDestinatario {get; set;}
    public DateOnly FechaCreacion {get; set;}
    public List<PresupuestoDetalle>? Detalle { get; set; } = new List<PresupuestoDetalle>();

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

    public double MontoPresupuestoConIva()//considerar iva 21
    {
        double totalConIva = (MontoPresupuesto() * 0.21) + MontoPresupuesto();

        return totalConIva;
    }
    
    public int CantidadProductos() //contar total de productos (sumador de todas las cantidades del detalle)
    {
        int totalProductos = 0;
        if (Detalle != null)
        {
            foreach (var D in Detalle)
            {
                totalProductos += D.Cantidad;
            }
            
        }
        return totalProductos;
    }
}