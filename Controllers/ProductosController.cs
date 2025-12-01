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

    public ProductosController( IProductoRepository prodRepo, IAuthenticationService authService)
    {
        // productoRepository = new ProductoRepository();
        _productoRepository = prodRepo;
        _authService = authService;
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpGet]
    public IActionResult Index()
    {
        // Aplicamos el chequeo de seguridad
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        List<Producto> productos = _productoRepository.ListarTodosLosProductos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult DetalleProducto(int id)
    {
        // Aplicamos el chequeo de seguridad
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Producto producto = _productoRepository.ObtenerPorId(id);
        if (producto == null) return NotFound();
        return View(producto);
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

    [HttpGet]
    public IActionResult ModificarProducto(int id)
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

    [HttpPost]
    public IActionResult ModificarProducto(int id, ProductoViewModel productoVM)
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

    [HttpGet]
    public IActionResult EliminarProducto(int id)
    {
        // Aplicamos el chequeo de seguridad
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        var producto = _productoRepository.ObtenerPorId(id);
        return View(producto);
    }
        
    [HttpPost]
    public IActionResult ConfirmarEliminarProducto(int id)
    {
        if (_productoRepository.ObtenerPorId(id) == null) return NotFound();
        _productoRepository.EliminarProducto(id);
        return RedirectToAction(nameof(Index));     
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