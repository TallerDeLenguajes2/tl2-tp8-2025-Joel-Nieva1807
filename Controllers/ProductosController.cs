using EspacioProductos;
using EspacioProductoViewModel; //Nuevo using
using Microsoft.AspNetCore.Mvc;


public class ProductosController : Controller
{

    private readonly ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }

    public IActionResult Index()
    {
        var lista = productoRepository.Getall();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProductoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken] //Se usa siempre en formularios POST, como Create, Edit, Delete
    public IActionResult Create(ProductoViewModel Productovm)
    {
        if (!ModelState.IsValid) return View(Productovm); //  Si falla: Devolvemos el ViewModel con los datos y errores a la Vista

        var Nuevoproducto = new Productos // 2. SI ES VÁLIDO: Mapeo Manual de VM a Modelo de Dominio
        {
            Descripcion = Productovm.Descripcion,
            Precio = Productovm.Precio
        };
        productoRepository.Create(Nuevoproducto);
        return RedirectToAction("Index");
    }


    public IActionResult Detalles(int id)
    {
        var producto = productoRepository.GetByld(id);
        if (producto == null) return NotFound();
        return View(producto);
    }


    [HttpGet]
    public IActionResult Edit(int id)
    {
        var producto = productoRepository.GetByld(id);
        if (producto == null) return NotFound();
        // Mapeo manual hacia ViewModel
        var productoVM = new ProductoViewModel
        {
            IdProducto = producto.IdProducto,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio
        };
        return View(productoVM);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProductoViewModel productoVM)
    {
        if (id != productoVM.IdProducto) return NotFound();
        //  1. CHEQUEO DE SEGURIDAD DEL SERVIDOR 
        if (!ModelState.IsValid) return View(productoVM);

        //  2. Mapeo Manual de VM a Modelo de Dominio

        var productoAEditar = new Productos
        {
            IdProducto = productoVM.IdProducto, //necesario para el update
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        // 3. Llamada al Repositorio 
        productoRepository.Update(id, productoAEditar);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = productoRepository.GetByld(id);
        if (producto == null) return NotFound();
        var productoAEliminar = new ProductoViewModel
        {
            IdProducto = producto.IdProducto,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio
        };
        return View(productoAEliminar);

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(ProductoViewModel productoVM)
    {
        /* if (!ModelState.IsValid) return View(productoVM);
        var productoAEliminar = new ProductoViewModel
        {
            IdProducto = productoVM.IdProducto,
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        }; */

        productoRepository.Delete(productoVM.IdProducto);
        return RedirectToAction("Index");
    }
}
