using System.Diagnostics;
using EspacioProductos;
using Microsoft.AspNetCore.Mvc;
using SistemaVentas.Web.ViewModels;
using SistemaVentas.Web.Interfaces;

public class ProductosController : Controller
{
    // Definimos las dependencias como interfaces (Abstracciones)
    private readonly IProductoRepository _productoRepository;
    private readonly IAuthenticationService _authService;
    private readonly ILogger<ProductosController> _logger; // Nuevo Logger

    // EL CONSTRUCTOR MÁGICO
    // El sistema inyectará automáticamente las instancias aquí.
    public ProductosController(IProductoRepository productoRepository, IAuthenticationService authService, ILogger<ProductosController> logger)
    {
        _productoRepository = productoRepository;
        _authService = authService;
        _logger = logger;
    }

    // --- MÉTODO AUXILIAR DE SEGURIDAD ---
    // Devuelve un IActionResult si falla (para redirigir) o null si todo está bien.
    private IActionResult CheckAdminPermissions()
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

    //A partir de aquí van todos los Action Methods (Get, Post,etc.) 
    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            // APLICAMOS EL CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;

            // Si pasa, ejecutamos la lógica normal

            // 1. Traemos las entidades de la DB
            var productosEntidad = _productoRepository.GetAll();

            // 2. Mapeamos la lista de Entidades a una lista de ViewModels
            // Usamos LINQ (.Select) para hacerlo en una sola línea elegante
            var productosVM = productosEntidad.Select(p => new ProductoViewModel
            {
                IdProducto = p.IdProducto,
                Descripcion = p.Descripcion,
                Precio = p.Precio
            }).ToList();

            // 3. Enviamos la lista de ViewModels
            return View(productosVM);

        }
        catch (Exception ex)
        {
            string mensaje = $"Error inesperado en index {ex.Message}\n";

            // REQUISITO: Loguear error completo
            _logger.LogError(mensaje);

            // Retornar vista de error o redirigir
            return RedirectToAction("Error", "Home");
        }

    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;

            if (id <= 0) return NotFound();
            var producto = _productoRepository.GetById(id);
            if (producto == null) return NotFound();

            var productoVM = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio

            };
            return View(productoVM);
        }
        catch (Exception ex)
        {
            // REQUISITO: Loguear error completo
            _logger.LogError(ex, "Error al obtener detalles del producto");

            // Retornar vista de error o redirigir
            return RedirectToAction("Error", "Home");

        }


    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;

            return View(new ProductoViewModel());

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
    public IActionResult Create(ProductoViewModel productoVM)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;


            if (!ModelState.IsValid) return View(productoVM);

            var nuevoProducto = new Productos
            {
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio

            };
            _productoRepository.Create(nuevoProducto);
            // Opcional: Log de éxito
            _logger.LogInformation($"Producto {nuevoProducto.Descripcion} creado.");
            return RedirectToAction("Index");

        }
        catch (Exception ex)
        {

            _logger.LogError(ex.ToString());
            // Volver a la vista con mensaje de error para el usuario
            ModelState.AddModelError("", "Ocurrió un error al guardar. Intente nuevamente.");
            return View(productoVM);
        }


    }

    [HttpGet]
    public IActionResult Actualizar(int id)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;


            if (id <= 0) return NotFound();
            var producto = _productoRepository.GetById(id);
            if (producto == null) return NotFound();

            var productoVM = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio
            };
            return View(productoVM);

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
    public IActionResult Actualizar(ProductoViewModel productoVM)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;


            if (!ModelState.IsValid) return View(productoVM);
            var producto = new Productos
            {
                IdProducto = productoVM.IdProducto,
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio

            };
            _productoRepository.Update(producto.IdProducto, producto);
            return RedirectToAction("Index");

        }
        catch (Exception ex)
        {

            _logger.LogError(ex.ToString());
            // Volver a la vista con mensaje de error para el usuario
            ModelState.AddModelError("", "Ocurrió un error al guardar. Intente nuevamente.");
            return View(productoVM);
        }


    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;


            if (id <= 0) return NotFound();
            var producto = _productoRepository.GetById(id);
            if (producto == null) return NotFound();

            var productoVM = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio
            };
            return View(productoVM);

        }
        catch (Exception ex)
        {

            // LOGUEO DEL ERROR TÉCNICO (Requisito TP 11)
            _logger.LogError(ex.ToString());

            // MENSAJE PARA EL USUARIO
            // Usamos TempData para que el mensaje "sobreviva" a la redirección
            TempData["MensajeError"] = "No se pudo cargar el producto para eliminar. Intente nuevamente.";

            // REDIRECCIÓN
            // Lo mandamos de vuelta al listado principal
            return RedirectToAction("Index");
        }

    }

    [HttpPost]
    [ActionName("Delete")] // IMPORTANTE: Mapea la URL /Delete a este método
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            // CANDADO
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;


            bool productoEliminado = _productoRepository.Delete(id);
            if (productoEliminado == false) return NotFound();
            return RedirectToAction("Index");

        }
        catch (Exception ex)
        {

            _logger.LogError(ex.ToString());
            // Volver a la vista con mensaje de error para el usuario
            // Opción A: Usar TempData (sobrevive a la redirección)
            TempData["Error"] = "Ocurrió un error al eliminar el producto.";
            return RedirectToAction("Index");
        }

    }

    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View(); //muestra vista de error
    }

}
