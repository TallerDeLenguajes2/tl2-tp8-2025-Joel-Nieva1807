using EspacioProductos; // O el namespace donde tengas tu modelo Productos

namespace SistemaVentas.Web.Interfaces
{
    public interface IProductoRepository
    {
        List<Productos> GetAll();
        Productos GetById(int id);
        void Create(Productos producto);
        void Update(int id, Productos producto);
        bool Delete(int id);
    }
}