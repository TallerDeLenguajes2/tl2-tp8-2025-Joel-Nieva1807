using EspacioProductos;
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

    public IActionResult Detalles(int id)
    {
        var producto = productoRepository.GetByld(id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Productos producto)
    {
        if (!ModelState.IsValid) return View(producto);
        productoRepository.Create(producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var productoEditado = productoRepository.GetByld(id);
        if (productoEditado == null) return NotFound();
        return View(productoEditado);
    }

    [HttpPost]
    public IActionResult Edit(int id, Productos producto)
    {
        productoRepository.Update(id, producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var productoAEliminar = productoRepository.GetByld(id);
        if (productoAEliminar == null) return NotFound();
        return View(productoAEliminar);
        
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int idProducto)
    {
        
        productoRepository.Delete(idProducto);
        return RedirectToAction("Index");
    }
}