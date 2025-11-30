using System.Collections.Generic;
using tl2_tp8_2025_jm07_web.Models; // Asegúrate de tener los using correctos

namespace tl2_tp8_2025_jm07_web.Interfaces;

// CUMPLE DI: Abstracción para el Repositorio de Presupuestos
public interface IPresupuestoRepository
{
    List<Presupuestos> ListarTodosLosPresupuestos();
        
    Presupuestos ObtenerPorId(int id);
        
    void CrearPresupuesto(Presupuestos presupuesto);
        
    void ModificarPresupuesto(Presupuestos presupuesto);
        
    void EliminarPresupuesto(int id);
        
    // Método clave del TP para la relación N:M
    void InsertarProductoYCantidad(int idPresupuesto, int idProducto, int cantidad);
}
