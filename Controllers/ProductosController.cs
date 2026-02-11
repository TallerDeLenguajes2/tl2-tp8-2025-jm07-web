using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Repositories;
using tl2_tp8_2025_jm07_web.ViewModels;
using tl2_tp8_2025_jm07_web.Interfaces;

namespace tl2_tp8_2025_jm07_web.Controllers;

public class ProductosController : Controller
{
    private IProductoRepository _productoRepository;
    private IAuthenticationService _authService;

    private readonly ILogger<ProductosController> _logger;

    public ProductosController( IProductoRepository prodRepo, IAuthenticationService authService, ILogger<ProductosController> logger)
    {
        // productoRepository = new ProductoRepository();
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
            // Aplicamos el chequeo de seguridad
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;
            
            List<Producto> productos = _productoRepository.ListarTodosLosProductos();
            return View(productos);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al listar prodcutos");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult DetalleProducto(int id)
    {
        try
        {
            // Aplicamos el chequeo de seguridad
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;
            
            Producto producto = _productoRepository.ObtenerPorId(id);
            if (producto == null) return NotFound();
            
            return View(producto);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener el producto con id {id}");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult CrearProducto()
    {
        // Aplicamos el chequeo de seguridad
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        return View();
    }

    [HttpPost]
    public IActionResult CrearProducto(ProductoViewModel productoVM)
    {
        try
        {
            // 1. CHEQUEO DE SEGURIDAD DEL SERVIDOR
            if (!ModelState.IsValid)
            {
                // Si falla: Devolvemos el ViewModel con los datos y errores a la Vista
                return View(productoVM);
            }
            // 2. SI ES VÁLIDO: Mapeo Manual de VM a Modelo de Dominio
            var nuevoProducto = new Producto
            {
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio
            };
            // 3. Llamada al Repositorio
            _productoRepository.CrearProducto(nuevoProducto);
            return RedirectToAction(nameof(Index));
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al crear un prodcuto");
            return RedirectToAction("Error");
        }
    }

    [HttpGet]
    public IActionResult ModificarProducto(int id)
    {
        try
        {
            // Aplicamos el chequeo de seguridad
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;
            
            var producto = _productoRepository.ObtenerPorId(id);
            
            if (producto == null) return NotFound();
            
            var prodVM = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio
            };
            
            return View(prodVM);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al intentar modificar un producto");
            return RedirectToAction("Error");
        }
        
    }

    [HttpPost]
    public IActionResult ModificarProducto(int id, ProductoViewModel productoVM)
    {
        try
        {
            if (id != productoVM.IdProducto) return NotFound();
            
            // 1. CHEQUEO DE SEGURIDAD DEL SERVIDOR
            if (!ModelState.IsValid)
            {
                return View(productoVM);
            }

            // 2. Mapeo Manual de VM a Modelo de Dominio
            var productoAEditar = new Producto
            {
                IdProducto = productoVM.IdProducto, // Necesario para el UPDATE
                Descripcion = productoVM.Descripcion,
                Precio = productoVM.Precio
            };
            
            // 3. Llamada al Repositorio
            _productoRepository.ModificarProducto(productoAEditar);
            return RedirectToAction(nameof(Index));
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al modificar un producto");
            return RedirectToAction("Error");
        } 
    }

    [HttpGet]
    public IActionResult EliminarProducto(int id)
    {
        try
        {
            // Aplicamos el chequeo de seguridad
            var securityCheck = CheckAdminPermissions();
            if (securityCheck != null) return securityCheck;
            
            var producto = _productoRepository.ObtenerPorId(id);
            return View(producto);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al intentar eliminar un producto");
            return RedirectToAction("Error");
        } 
    }
        
    [HttpPost]
    public IActionResult ConfirmarEliminarProducto(int id)
    {
        try
        {
            if (_productoRepository.ObtenerPorId(id) == null) return NotFound();
            _productoRepository.EliminarProducto(id);
            return RedirectToAction(nameof(Index)); 
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar la eliminacion de un producto");
            return RedirectToAction("Error");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private IActionResult CheckAdminPermissions()
    {
        // 1. No logueado? -> Login (Punto 2.e.iii)
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }
        
        // 2. No es Administrador? -> Error (Punto 2.e.i)
        if (!_authService.HasAccessLevel("Administrador"))
        {
            // Usamos Error403 o redirigimos al Login si no existe vista de error.
            return RedirectToAction(nameof(AccesoDenegado)); 
        }
        return null; // Permiso concedido
    }

    public IActionResult AccesoDenegado()
    {
        // El usuario está logueado, pero no tiene el rol suficiente.
        return View();
    }   
}