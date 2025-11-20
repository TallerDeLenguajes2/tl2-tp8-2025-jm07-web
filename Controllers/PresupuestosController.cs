using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Repositories;
using tl2_tp8_2025_jm07_web.ViewModels; //Necesario para poder llegar a los ViewModels
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList


namespace tl2_tp8_2025_jm07_web.Controllers;

public class PresupuestosController : Controller
{
    private PresupuestosRepository presupuestosRepository;

    // Necesitamos el repositorio de Productos para llenar el dropdown
    private ProductoRepository productoRepository;
    public PresupuestosController()
    {
        presupuestosRepository = new PresupuestosRepository();
        productoRepository = new ProductoRepository();
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpGet]
    public IActionResult Index()
    {
        List<Presupuestos> presupuestos = presupuestosRepository.ListarTodosLosPresupuestos();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult CrearPresupuesto()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CrearPresupuesto(Presupuestos nuevoPresupuesto)
    {
        presupuestosRepository.CrearPresupuesto(nuevoPresupuesto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult DetallePresupuesto(int id)
    {
        var presupuesto = presupuestosRepository.ObtenerPorId(id);
        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult ModificarPresupuesto(int id)
    {
        var presupuesto = presupuestosRepository.ObtenerPorId(id);
        return View(presupuesto);
    }

    [HttpPost]
    public IActionResult ModificarPresupuesto(Presupuestos presupuesto)
    {
        presupuestosRepository.ModificarPresupuesto(presupuesto.IdPresupuesto, presupuesto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult EliminarPresupuesto(int id)
    {
        return View(id);
    }
        
    [HttpGet]
    public IActionResult ConfirmarEliminarPresupuesto(int id)
    {
        if (presupuestosRepository.ObtenerPorId(id) == null) return NotFound();
        presupuestosRepository.EliminarPresupuesto(id);
        return RedirectToAction("Index");     
    }

    // GET: Presupuestos/AgregarProducto
    public IActionResult AgregarProducto(int id)
    {
        // 1. Obtener los productos para el SelectList
        List<Producto> productos = productoRepository.ListarTodosLosProductos();
        // 2. Crear el ViewModel
        AgregarProductoViewModel model = new AgregarProductoViewModel
        {
            IdPresupuesto = id, // Pasamos el ID del presupuesto actual
            // 3. Crear el SelectList
            ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
        };
        return View(model);
    }

    // ❗ El Método CLAVE para la validación de la cantidad
    // POST: Presupuestos/AgregarProducto
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        // 1. Chequeo de Seguridad para la Cantidad
        if (!ModelState.IsValid)
        {
            // LÓGICA CRÍTICA DE RECARGA: Si falla la validación,
            // debemos recargar el SelectList porque se pierde en el POST.
            var productos = productoRepository.ListarTodosLosProductos();
            model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
            
            // Devolvemos el modelo con los errores y el dropdown recargado
            return View(model);
        }
        
        // 2. Si es VÁLIDO: Llamamos al repositorio para guardar la relación
        presupuestosRepository.InsertarProductoYCantidadEnPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
        
        // 3. Redirigimos al detalle del presupuesto
        return RedirectToAction(nameof(DetallePresupuesto), new { id = model.IdPresupuesto });
    }
}