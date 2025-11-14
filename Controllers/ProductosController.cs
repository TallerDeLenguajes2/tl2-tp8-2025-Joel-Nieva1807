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
}