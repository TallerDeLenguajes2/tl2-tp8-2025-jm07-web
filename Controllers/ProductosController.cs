using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Repositories;
using tl2_tp8_2025_jm07_web.ViewModels; 

namespace tl2_tp8_2025_jm07_web.Controllers;

public class ProductosController : Controller
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpGet]
    public IActionResult Index()
    {
        List<Producto> productos = productoRepository.ListarTodosLosProductos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult CrearProducto()
    {
        return View(new ProductoViewModel());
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
        productoRepository.CrearProducto(nuevoProducto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ModificarProducto(int id)
    {
        var producto = productoRepository.ObtenerPorId(id);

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
        productoRepository.ModificarProducto(productoAEditar);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult EliminarProducto(int id)
    {
        var producto = productoRepository.ObtenerPorId(id);
        return View(producto);
    }
        
    [HttpPost]
    public IActionResult ConfirmarEliminarProducto(int id)
    {
        if (productoRepository.ObtenerPorId(id) == null) return NotFound();
        productoRepository.EliminarProducto(id);
        return RedirectToAction(nameof(Index));     
    }
}