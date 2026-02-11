using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Repositories;
using tl2_tp8_2025_jm07_web.ViewModels; //Necesario para poder llegar a los ViewModels
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList
using tl2_tp8_2025_jm07_web.Interfaces;


namespace tl2_tp8_2025_jm07_web.Controllers;

public class PresupuestosController : Controller
{
    private IPresupuestoRepository _presupuestosRepository;
    private IProductoRepository _productoRepository; // Necesitamos el repositorio de Productos para llenar el dropdown
    private IAuthenticationService _authService;
    private readonly ILogger<PresupuestosController> _logger;

    public PresupuestosController(IPresupuestoRepository repo, IProductoRepository prodRepo, IAuthenticationService authService, ILogger<PresupuestosController> logger)
    {
        _presupuestosRepository = repo;
        _productoRepository = prodRepo;
        _authService = authService;
        _logger = logger;
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            // Comprobación manual de autenticación
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }
            
            if (_authService.HasAccessLevel("Administrador") || _authService.HasAccessLevel("Cliente") )
            {
                //si es admin o cliente entra
                var presupuestos = _presupuestosRepository.ListarTodosLosPresupuestos();
                return View(presupuestos);
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al listar los Presupuestos");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult CrearPresupuesto()
    {
        try
        {
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }
            
            // Comprobación manual de nivel de acceso
            if (!_authService.HasAccessLevel("Administrador"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }
            
            // Se retorna un VM vacío para el formulario
            return View(new PresupuestoViewModel());
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al intentar crear un Presupuesto");
            return RedirectToAction("Error");
        }
    }

    [HttpPost]
    public IActionResult CrearPresupuesto(PresupuestoViewModel presupuestoVM)
    {
        try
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
            
            // 3. SI ES VÁLIDO: Mapeo Manual (VM -> Modelo de Dominio)
            Presupuestos nuevoPresupuesto = new Presupuestos
            {
                NombreDestinatario = presupuestoVM.NombreDestinatario,
                FechaCreacion = presupuestoVM.FechaCreacion
            };
            
            // 4. Llamada al Repositorio
            _presupuestosRepository.CrearPresupuesto(nuevoPresupuesto);
            return RedirectToAction(nameof(Index));
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al crear un Presupuesto");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult DetallePresupuesto(int id)
    {
        try
        {
            var presupuesto = _presupuestosRepository.ObtenerPorId(id);
            if (presupuesto == null)
            {
                return NotFound();
            } 
            return View(presupuesto);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al mostrar los detalles de un Presupuesto");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult ModificarPresupuesto(int id)
    {
        try
        {
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }

            // Comprobación manual de nivel de acceso
            if (!_authService.HasAccessLevel("Administrador"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            var presupuesto = _presupuestosRepository.ObtenerPorId(id);
            if (presupuesto == null) return NotFound();

            // Mapeo inverso (Modelo de Dominio -> VM) para la vista GET
            var presupuestoVM = new PresupuestoViewModel
            {
                IdPresupuesto = presupuesto.IdPresupuesto,
                NombreDestinatario = presupuesto.NombreDestinatario,
                FechaCreacion = presupuesto.FechaCreacion
            };
            return View(presupuestoVM);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al intenar modificar un Presupuesto");
            return RedirectToAction("Error");
        }
    }

    [HttpPost]
    public IActionResult ModificarPresupuesto(int id, PresupuestoViewModel presupuestoVM)
    {
        try
        {
            if (id != presupuestoVM.IdPresupuesto) return NotFound();
            
            // 1. VALIDACIÓN: La fecha no puede ser futura
            if (presupuestoVM.FechaCreacion > DateTime.Today)
            {
                ModelState.AddModelError("FechaCreacion", "La fecha ingresada no es válida.");
            }

            // 2. CHEQUEO DE SEGURIDAD
            if (!ModelState.IsValid)
            {
                // Si falla: Retorna a la vista con el VM
                return View(presupuestoVM); 
            }

            // 3. Mapeo Manual (VM -> Modelo de Dominio)
            Presupuestos presupuestoAEditar = new Presupuestos
            {
                IdPresupuesto = presupuestoVM.IdPresupuesto,
                NombreDestinatario = presupuestoVM.NombreDestinatario,
                FechaCreacion = presupuestoVM.FechaCreacion
            };

            // 4. Llamada al Repositorio
            _presupuestosRepository.ModificarPresupuesto(presupuestoAEditar);
            return RedirectToAction(nameof(Index));
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al modificar un Presupuesto");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult EliminarPresupuesto(int id)
    {
        try
        {
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }

            // Comprobación manual de nivel de acceso
            if (!_authService.HasAccessLevel("Administrador"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            var presupuesto = _presupuestosRepository.ObtenerPorId(id);
            if (presupuesto == null)
            {
                return NotFound();
            }

            return View(presupuesto);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar un Presupuesto");
            return RedirectToAction("Error");
        }
    }
        
    [HttpPost]
    public IActionResult ConfirmarEliminarPresupuesto(int id)
    {
        try
        {
            _presupuestosRepository.EliminarPresupuesto(id);
            return RedirectToAction(nameof(Index));  
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar la eliminacion de un Presupuesto");
            return RedirectToAction("Error");
        }  
    }

    [HttpGet]
    public IActionResult AgregarProducto(int id)
    {
        try
        {
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Login");
            }

            // Comprobación manual de nivel de acceso
            if (!_authService.HasAccessLevel("Administrador"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            // 1. Obtener los productos para el SelectList
            List<Producto> productos = _productoRepository.ListarTodosLosProductos();

            // 2. Crear el ViewModel
            AgregarProductoViewModel model = new AgregarProductoViewModel
            {
                IdPresupuesto = id, // Pasamos el ID del presupuesto actual
                // 3. Crear el SelectList
                ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
            };
            return View(model);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al intentar agregar un Producto");
            return RedirectToAction("Error");
        }  
    }

    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        try
        {
            // 1. Chequeo de Seguridad para la Cantidad
            if (!ModelState.IsValid)
            {
                // LÓGICA CRÍTICA DE RECARGA: Si la validación falla (ej. Cantidad < 1),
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
                var productos = _productoRepository.ListarTodosLosProductos();
                model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
                
                // Devolvemos el modelo con los errores y el dropdown recargado
                return View(model);
            } 
            
            // 2. Si es VÁLIDO: Llamamos al repositorio para guardar la relación
            _presupuestosRepository.InsertarProductoYCantidad(model.IdPresupuesto, model.IdProducto, model.Cantidad);
            
            // 3. Redirigimos al detalle del presupuesto
            return RedirectToAction(nameof(DetallePresupuesto), new { id = model.IdPresupuesto });
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al agregar un Producto");
            return RedirectToAction("Error");
        }
        
    }

    // Nueva Acción: Simplemente devuelve una vista estática con el mensaje.
    public IActionResult AccesoDenegado()
    {
        // El usuario está logueado, pero no tiene el rol suficiente.
        return View();
    }    
        
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}