using EspacioPresupuestos; // O el namespace donde tengas tu modelo Presupuestos

namespace SistemaVentas.Web.Interfaces
{
    public interface IPresupuestoRepository
    {
        List<Presupuestos> GetAll();
        Presupuestos GetById(int id);
        void Create(Presupuestos presupuesto);
        void Edit(int id, Presupuestos presupuesto); 
        bool Delete(int id);
        
        // Método importante para el detalle que hicimos en el TP9
        void Update(int idPresupuesto, int idProducto, int cantidad); 
    }
}