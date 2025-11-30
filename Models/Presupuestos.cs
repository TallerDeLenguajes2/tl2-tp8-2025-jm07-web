namespace tl2_tp8_2025_jm07_web.Models;

public class Presupuestos
{
    private const decimal IVA = 0.21m; // 21% de IVA

    public int IdPresupuesto { get; set; }
    public string NombreDestinatario { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<PresupuestosDetalle> Detalle { get; set; } = new List<PresupuestosDetalle>();

    //Metodos
    public decimal MontoPresupuesto()
    {
        decimal monto = Detalle.Sum(d => d.Producto.Precio * d.Cantidad);
        return monto;
    }

    public decimal MontoPresupuestoConIva()
    {
        decimal montoConIVA = MontoPresupuesto() * (1 + IVA);
        return montoConIVA;
    }

    public int CantidadProductos()
    {
        int cantidad = Detalle.Sum(d => d.Cantidad);
        return cantidad;
    }
}