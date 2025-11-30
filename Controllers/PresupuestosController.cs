using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Repositories;
using tl2_tp8_2025_jm07_web.ViewModels; //Necesario para poder llegar a los ViewModels
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList


namespace tl2_tp8_2025_jm07_web.Controllers;

public class PresupuestosController : Controller
{
    private readonly PresupuestosRepository presupuestosRepository;
    private readonly ProductoRepository productoRepository; // Necesitamos el repositorio de Productos para llenar el dropdown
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
        return View(new PresupuestoViewModel()); 
    }

    [HttpPost]
    public IActionResult CrearPresupuesto(PresupuestoViewModel presupuestoVM)
    {
        // VALIDACIÓN: La fecha no puede ser futura
        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha ingresada no es válida.");
        }

        // 2. CHEQUEO DE SEGURIDAD (incluye el error de Fecha si se añadió)
        if (!ModelState.IsValid)
        {
                //Si falla: Retorna a la misma vista con el VM para mostrar los errores
            return View(presupuestoVM); 
        }

        Presupuestos nuevoPresupuesto = new Presupuestos
        {
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion
        };
        
        presupuestosRepository.CrearPresupuesto(nuevoPresupuesto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult DetallePresupuesto(int id)
    {
        var presupuesto = presupuestosRepository.ObtenerPorId(id);
        if (presupuesto == null)
        {
            return NotFound();
        }
        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult ModificarPresupuesto(int id)
    {
        var presupuesto = presupuestosRepository.ObtenerPorId(id);
        if (presupuesto == null) return NotFound();

        var presupuestoVM = new PresupuestoViewModel
        {
            IdPresupuesto = presupuesto.IdPresupuesto,
            NombreDestinatario = presupuesto.NombreDestinatario,
            FechaCreacion = presupuesto.FechaCreacion
        };
        return View(presupuestoVM);
    }

    [HttpPost]
    public IActionResult ModificarPresupuesto(int id, PresupuestoViewModel presupuestoVM)
    {
        if (id != presupuestoVM.IdPresupuesto) return NotFound();

        // VALIDACIÓN: La fecha no puede ser futura
        if (presupuestoVM.FechaCreacion > DateTime.Today)
        {
            ModelState.AddModelError("FechaCreacion", "La fecha ingresada no es válida.");
        }

        Presupuestos presupuestoAEditar = new Presupuestos
        {
            IdPresupuesto = presupuestoVM.IdPresupuesto,
            NombreDestinatario = presupuestoVM.NombreDestinatario,
            FechaCreacion = presupuestoVM.FechaCreacion
        };

        presupuestosRepository.ModificarPresupuesto(presupuestoAEditar);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult EliminarPresupuesto(int id)
    {
        var presupuesto = presupuestosRepository.ObtenerPorId(id);
        if (presupuesto == null)
        {
            return NotFound();
        }
        return View(presupuesto);
    }
        
    [HttpPost]
    public IActionResult ConfirmarEliminarPresupuesto(int id)
    {
        presupuestosRepository.EliminarPresupuesto(id);
        return RedirectToAction(nameof(Index));     
    }

    [HttpGet]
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

    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        // 1. Chequeo de Seguridad para la Cantidad
        if (!ModelState.IsValid)
        {
            // ❌ LÓGICA CRÍTICA DE RECARGA: Si la validación falla (ej. Cantidad < 1),
            // Muestra todos los errores en la Consola/Debug Output de Visual Studio
            foreach (var modelStateKey in ModelState.Keys)
            {
                var modelStateVal = ModelState[modelStateKey];
                foreach (var error in modelStateVal.Errors)
                {
                    // Imprime el nombre del campo y el error de validación exacto.
                    Console.WriteLine($"Error en el campo '{modelStateKey}': {error.ErrorMessage}");
                }
            }
    
            // DEBEMOS recargar el SelectList antes de devolver la vista.
            var productos = productoRepository.ListarTodosLosProductos();
            model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");

            // Devolvemos el modelo con los errores y el dropdown recargado
            return View(model);
        }

        
        // 🟢 2. Si es VÁLIDO: Llamamos al repositorio para guardar la relación
        presupuestosRepository.InsertarProductoYCantidad(model.IdPresupuesto, model.IdProducto, model.Cantidad);

        // 3. Redirigimos al detalle del presupuesto
        return RedirectToAction(nameof(DetallePresupuesto), new { id = model.IdPresupuesto });
    }
}