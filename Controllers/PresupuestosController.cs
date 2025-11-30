using EspacioAgregarDetalleViewModel;
using EspacioPresupuestos;
using EspacioPresupuestoViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PresupuestosController : Controller
{
    private readonly PresupuestoRepository _presupuestoRepo;
    private readonly ProductoRepository _productoRepo;
    public PresupuestosController()
    {
        _presupuestoRepo = new PresupuestoRepository();
        _productoRepo = new ProductoRepository();
    }

    //Get
    public ActionResult Index()
    {
        var lista = _presupuestoRepo.Getall(); // devuelve List<Presupuestos>
        return View(lista);
    }

    //Get
    public ActionResult Details(int id)//muestra encabezado + productos del presupuestos
    {
        var presupuesto = _presupuestoRepo.GetByld(id); //Debe traer Detalle con productos

        if (presupuesto == null) return NotFound();
        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var presupuestoVM = new PresupuestoCreateViewModel
        {
            FechaCreacion = DateTime.Today
        };
        return View(presupuestoVM);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PresupuestoCreateViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var presupuesto = new Presupuestos
        {
            NombreDestinatario = vm.NombreDestinatario,
            FechaCreacion = DateOnly.FromDateTime(vm.FechaCreacion)
        };

        _presupuestoRepo.Create(presupuesto);
        return RedirectToAction(nameof(Index));
    }
    // GET: /Presupuestos/AgregarProducto/5
    [HttpGet]
    public IActionResult AgregarProducto(int id) // id = IdPresupuesto
    {
        var presupuesto = _presupuestoRepo.GetByld(id);
        if (presupuesto == null) return NotFound();

        var productos = _productoRepo.Getall(); // devuelve List<Productos>

        var vm = new AgregarDetalleViewModel
        {
            IdPresupuesto = id,
            Productos = productos.Select(p => new SelectListItem
            {
                Value = p.IdProducto.ToString(),
                Text = $"{p.Descripcion} - ${p.Precio}"
            })
        };

        return View(vm);
    }

    // POST: /Presupuestos/AgregarProducto
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AgregarProducto(AgregarDetalleViewModel vm)
    {
        // Cuando la validación falla debemos recargar la lista de productos para la vista
        if (!ModelState.IsValid)
        {
            vm.Productos = _productoRepo.Getall().Select(p => new SelectListItem
            {
                Value = p.IdProducto.ToString(),
                Text = $"{p.Descripcion} - ${p.Precio}"
            });
            return View(vm);
        }

        // Llamada al repositorio para insertar en PresupuestosDetalle
        _presupuestoRepo.Update(vm.IdPresupuesto, vm.IdProducto, vm.Cantidad);

        return RedirectToAction("Details", new { id = vm.IdPresupuesto });
    }

    // Opcional: eliminar presupuesto
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var presupuesto = _presupuestoRepo.GetByld(id);
        if (presupuesto == null) return NotFound();
        return View(presupuesto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(Presupuestos presupuesto)
    {
        _presupuestoRepo.Delete(presupuesto.IdPresupuesto);
        return RedirectToAction(nameof(Index));
    }
}

