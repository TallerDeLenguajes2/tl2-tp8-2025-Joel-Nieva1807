using EspacioPresupuestos;
using Microsoft.AspNetCore.Mvc;
using SistemaVentas.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaVentas.Web.Interfaces;

namespace SistemaVentas.Web.Controllers
{
    public class PresupuestosController : Controller
    {
        // Dependencias privadas
        private readonly IPresupuestoRepository _presupuestoRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IAuthenticationService _authService;
        private readonly ILogger<PresupuestosController> _logger; // Nuevo Logger

        // CONSTRUCTOR CON INYECCIÓN DE DEPENDENCIAS
        // Pedimos todo lo que necesitamos para trabajar
        // El sistema inyectará automáticamente las instancias aquí.
        public PresupuestosController(IPresupuestoRepository presupuestoRepository, IProductoRepository productoRepository, IAuthenticationService authService, ILogger<PresupuestosController> logger)
        {
            _presupuestoRepository = presupuestoRepository;
            _productoRepository = productoRepository;
            _authService = authService;
            _logger = logger;
        }

        // --- MÉTODO AUXILIAR DE SEGURIDAD ---

        // 1. Check para LECTURA (Index, Details): Pasan Admin Y Cliente
        private IActionResult CheckReadPermissions()
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // Si NO es Admin Y TAMPOCO es Cliente -> Acceso Denegado
            if (!_authService.HasAccessLevel("Administrador") && !_authService.HasAccessLevel("Cliente"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }
            return null; // Pase adelante
        }


        // 2. Check para ESCRITURA (Create, Edit, Delete): Solo pasa Admin
        private IActionResult CheckWritePermissions()
        {
            // 1. ¿Está logueado?
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }

            // 2. ¿Es Administrador?
            if (!_authService.HasAccessLevel("Administrador"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            // 3. Pase, amigo.
            return null;
        }

        //Acciones del Controlador
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                // Seguridad: Lectura
                var securityCheck = CheckReadPermissions();
                if (securityCheck != null) return securityCheck;

                // 1. Traemos las entidades de la DB
                var PresupuestosEntidad = _presupuestoRepository.GetAll();

                // 2. Mapeamos la lista de Entidades a una lista de ViewModels
                // Usamos LINQ (.Select) para hacerlo en una sola línea elegante
                var PresupuestosVM = PresupuestosEntidad.Select(p => new PresupuestoViewModel
                {
                    IdPresupuesto = p.IdPresupuesto,
                    NombreDestinatario = p.NombreDestinatario,
                    FechaCreacion = p.FechaCreacion,

                }).ToList();

                // 3. Enviamos la lista de ViewModels
                return View(PresupuestosVM);

            }
            catch (Exception ex)
            {

                // REQUISITO: Loguear error completo
                _logger.LogError(ex.ToString());

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");
            }

        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                // Seguridad: Lectura
                var securityCheck = CheckReadPermissions();
                if (securityCheck != null) return securityCheck;


                if (id <= 0) return NotFound();
                Presupuestos presupuesto = _presupuestoRepository.GetById(id);
                if (presupuesto == null) return NotFound();

                var presupuestoDetalleVM = new PresupuestoViewModel
                {
                    IdPresupuesto = presupuesto.IdPresupuesto,
                    NombreDestinatario = presupuesto.NombreDestinatario,
                    FechaCreacion = presupuesto.FechaCreacion,
                    CantidadProductos = presupuesto.CantidadProductos(),
                    MontoTotal = presupuesto.MontoPresupuesto(),
                    MontoTotalConIVA = presupuesto.MontoPresupuestoConIva(),
                    Detalle = presupuesto.Detalle


                };
                return View(presupuestoDetalleVM);
            }
            catch (Exception ex)
            {
                // REQUISITO: Loguear error completo
                _logger.LogError(ex, "Error al obtener detalles del presupuesto");

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");

            }


        }

        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                // SEGURIDAD: ESCRITURA (Solo Admin)
                var security = CheckWritePermissions();
                if (security != null) return security;

                // Opcional: inicializar la fecha por defecto para facilitarle al usuario
                var nuevoPresupuesto = new PresupuestoViewModel { FechaCreacion = DateOnly.FromDateTime(DateTime.Now) };
                return View(nuevoPresupuesto);

            }
            catch (Exception ex)
            {

                // REQUISITO: Loguear error completo
                _logger.LogError(ex, "Error al procesar los datos");

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");

            }

        }

        [HttpPost]
        public IActionResult Create(PresupuestoViewModel presupuestoVM)
        {

            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;


                if (!ModelState.IsValid) return View(presupuestoVM);
                var presupuesto = new Presupuestos
                {
                    IdPresupuesto = presupuestoVM.IdPresupuesto,
                    NombreDestinatario = presupuestoVM.NombreDestinatario,
                    FechaCreacion = presupuestoVM.FechaCreacion,
                };
                _presupuestoRepository.Create(presupuesto);
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                // Volver a la vista con mensaje de error para el usuario
                ModelState.AddModelError("", "Ocurrió un error al guardar. Intente nuevamente.");
                return View(presupuestoVM);

            }

        }

        [HttpGet]
        public IActionResult Actualizar(int id)
        {
            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;

                if (id <= 0) return NotFound();
                var presupuesto = _presupuestoRepository.GetById(id);
                if (presupuesto == null) return NotFound();

                var presupuestoVM = new PresupuestoViewModel()
                {
                    IdPresupuesto = presupuesto.IdPresupuesto,
                    NombreDestinatario = presupuesto.NombreDestinatario,
                    FechaCreacion = presupuesto.FechaCreacion

                };
                return View(presupuestoVM);

            }
            catch (Exception ex)
            {
                // REQUISITO: Loguear error completo
                _logger.LogError(ex, "Error al procesar los datos");

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");


            }


        }

        [HttpPost]
        public IActionResult Actualizar(PresupuestoViewModel presupuestoVM)
        {

            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;


                if (!ModelState.IsValid) return View(presupuestoVM);
                var presupuesto = new Presupuestos()
                {
                    IdPresupuesto = presupuestoVM.IdPresupuesto,
                    NombreDestinatario = presupuestoVM.NombreDestinatario,
                    FechaCreacion = presupuestoVM.FechaCreacion

                };
                _presupuestoRepository.Edit(presupuesto.IdPresupuesto, presupuesto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                // Volver a la vista con mensaje de error para el usuario
                ModelState.AddModelError("", "Ocurrió un error al guardar. Intente nuevamente.");
                return View(presupuestoVM);

            }



        }


        //se puede mejorar:
        // ---------------------------------------------------------
        // ETAPA: AGREGAR PRODUCTO (Relación Uno a Muchos)
        // ---------------------------------------------------------

        [HttpGet]
        public IActionResult AgregarProducto(int id)
        {
            try
            {
                // SEGURIDAD: ESCRITURA (Modificar el detalle es escribir)
                var security = CheckWritePermissions();
                if (security != null) return security;


                // 1. Buscamos el presupuesto para obtener el nombre (Contexto visual)
                var presupuesto = _presupuestoRepository.GetById(id);
                if (presupuesto == null) return NotFound();

                // 2. Obtenemos la lista de productos disponibles desde la BD
                var productos = _productoRepository.GetAll();

                // 3. Armamos el ViewModel
                var viewModel = new AgregarProductoViewModel
                {
                    IdPresupuesto = id,
                    NombrePresupuesto = presupuesto.NombreDestinatario, // Para mostrar en el título

                    // 4. Cargamos el Dropdown (SelectList)
                    // - source: productos
                    // - value: "IdProducto" (lo que se guarda)
                    // - text: "Descripcion" (lo que ve el usuario)
                    ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
                };

                return View(viewModel);

            }
            catch (Exception ex)
            {
                // REQUISITO: Loguear error completo
                _logger.LogError(ex, "Error al procesar los datos");

                // Retornar vista de error o redirigir
                return RedirectToAction("Error", "Home");


            }

        }

        [HttpPost]
        public IActionResult AgregarProducto(AgregarProductoViewModel vm)
        {
            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;


                if (ModelState.IsValid)
                {
                    // A. Si pasa la validación, llamamos al repositorio
                    _presupuestoRepository.Update(vm.IdPresupuesto, vm.IdProducto, vm.Cantidad);

                    // B. Volvemos al detalle del presupuesto modificado
                    return RedirectToAction("Details", new { id = vm.IdPresupuesto });
                }

                // C. SI HAY ERROR (Ej: Cantidad negativa):
                // Es OBLIGATORIO recargar la lista de productos porque HTTP no la mantiene.
                var productos = _productoRepository.GetAll();
                vm.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");

                // D. Devolvemos la vista con los errores y el dropdown recargado
                return View(vm);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex.ToString());
                ModelState.AddModelError("", "Ocurrió un error al guardar. Intente nuevamente.");

                // RECARGAR LA LISTA PARA QUE LA VISTA NO FALLE
                var productos = _productoRepository.GetAll();
                vm.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");

                return View(vm);
            }

        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;


                if (id <= 0) return NotFound();
                var presupuesto = _presupuestoRepository.GetById(id);
                if (presupuesto == null) return NotFound();

                var presupuestoVM = new PresupuestoViewModel
                {
                    IdPresupuesto = presupuesto.IdPresupuesto,
                    NombreDestinatario = presupuesto.NombreDestinatario,
                    FechaCreacion = presupuesto.FechaCreacion,
                    CantidadProductos = presupuesto.CantidadProductos(),
                    MontoTotalConIVA = presupuesto.MontoPresupuestoConIva(),

                };
                return View(presupuestoVM);
            }
            catch (Exception ex)
            {
                // LOGUEO DEL ERROR TÉCNICO (Requisito TP 11)
                _logger.LogError(ex.ToString());

                // MENSAJE PARA EL USUARIO
                // Usamos TempData para que el mensaje "sobreviva" a la redirección
                TempData["MensajeError"] = "No se pudo cargar el presupuesto para eliminar. Intente nuevamente.";

                // REDIRECCIÓN
                // Lo mandamos de vuelta al listado principal
                return RedirectToAction("Index");

            }


        }

        [HttpPost]
        [ActionName("Delete")] // Esto permite que el método se llame igual que el GET aunque los parámetros cambien
        public IActionResult DeleteConfirmed(int idPresupuesto)
        {
            try
            {
                // SEGURIDAD: ESCRITURA
                var security = CheckWritePermissions();
                if (security != null) return security;


                var presupuestoEliminado = _presupuestoRepository.Delete(idPresupuesto); //sera de tipo booleano
                if (!presupuestoEliminado) return NotFound();
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                // Volver a la vista con mensaje de error para el usuario
                // Opción A: Usar TempData (sobrevive a la redirección)
                TempData["Error"] = "Ocurrió un error al eliminar el presupuesto.";
                return RedirectToAction("Index");


            }


        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }


    }

}

