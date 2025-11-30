using System.Collections.Generic;
using tl2_tp8_2025_jm07_web.Models; // Asume que Producto está en la carpeta Models

namespace tl2_tp8_2025_jm07_web.Interfaces;

// CUMPLE DI: Abstracción del Repositorio de Productos
public interface IProductoRepository
{
    // El método GetAll devuelve una lista de Producto
    List<Producto> ListarTodosLosProductos();
        
    // El método GetById devuelve un único Producto o null
    Producto ObtenerPorId(int id);
        
    // El método Add recibe un Producto para dar de alta
    void CrearProducto(Producto producto);
        
    // El método Update recibe un Producto para modificar
    void ModificarProducto(Producto producto);
        
    // El método Delete recibe el ID del producto a eliminar
    void EliminarProducto(int id);
}
