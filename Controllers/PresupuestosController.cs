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
}
