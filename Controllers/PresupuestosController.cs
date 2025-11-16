using EspacioPresupuestos;
using Microsoft.AspNetCore.Mvc;

public class PresupuestosController : Controller
{
    private readonly PresupuestoRepository presupuestoRepository;
    public PresupuestosController()
    {
        presupuestoRepository = new PresupuestoRepository();
    }

    public ActionResult Index()
    {
        var lista = presupuestoRepository.Getall();
        return View(lista);
    }

    public ActionResult Details(int id)//muestra encabezado + productos del presupuestos
    {
        var presupuesto = presupuestoRepository.GetByld(id);

        if (presupuesto == null) return NotFound();
        return View(presupuesto);
    }

    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Create(Presupuestos presupuesto)
    {
        if(!ModelState.IsValid) return View(presupuesto);
        presupuestoRepository.Create(presupuesto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var presupuestoAEliminar = presupuestoRepository.GetByld(id);
        if (presupuestoAEliminar == null) return NotFound();
        return View(presupuestoAEliminar);
        
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int idPresupuesto)
    {
        
        presupuestoRepository.Delete(idPresupuesto);
        return RedirectToAction("Index");
    }
   
    
}
