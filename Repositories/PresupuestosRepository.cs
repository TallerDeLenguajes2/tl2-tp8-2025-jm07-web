using Microsoft.Data.Sqlite;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Interfaces;

namespace tl2_tp8_2025_jm07_web.Repositories;

public class PresupuestosRepository: IPresupuestoRepository
{
    //Conexion con mi base de datos
    private readonly string cadenaConexion = "Data Source=DB/Tienda.db;";

    // Mantenemos Acoplamiento Fuerte: El Repositorio de Presupuestos
    // instancia al Repositorio de Productos para obtener los detalles.
    private readonly ProductoRepository productoRepo = new ProductoRepository();

    public void CrearPresupuesto(Presupuestos presupuesto)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        var sql = "INSERT INTO presupuestos (NombreDestinatario, FechaCreacion) VALUES (@NombreDestinatario, @FechaCreacion)";

        var comando = new SqliteCommand(sql, conexion);

        comando.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.NombreDestinatario));
        comando.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));

        comando.ExecuteNonQuery();

        conexion.Close();
    }

    public List<Presupuestos> ListarTodosLosPresupuestos()
    {
        var presupuestos = new List<Presupuestos>();
        
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql = @"SELECT * FROM presupuestos;";

        using var comando = new SqliteCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            var p = new Presupuestos
            {
                IdPresupuesto = Convert.ToInt32(lector["IdPresupuesto"]),
                NombreDestinatario = lector["NombreDestinatario"].ToString(),
                FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]),
                Detalle = new List<PresupuestosDetalle>()
            };
            presupuestos.Add(p);
        }
        
        conexion.Close();
        return presupuestos;
    }

    public Presupuestos ObtenerPorId(int id)
    {
        Presupuestos presupuesto = null;

        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql = "SELECT * FROM presupuestos WHERE IdPresupuesto = @id";

        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@id", id));

        using var lector = comando.ExecuteReader();

        if (lector.Read())
        {
            presupuesto = new Presupuestos
            {
                IdPresupuesto = Convert.ToInt32(lector["IdPresupuesto"]),
                NombreDestinatario = lector["NombreDestinatario"].ToString(),
                FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]),
            };
        }

        // Lógica Crítica: Cargar los detalles del presupuesto
        presupuesto.Detalle = ObtenerDetalles(id);

        lector.Close();

        return presupuesto;
    }

    public void ModificarPresupuesto(Presupuestos presupuesto)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql = "UPDATE presupuestos SET NombreDestinatario = @NombreDestinatario, FechaCreacion = @FechaCreacion WHERE IdPresupuesto = @IdPresupuesto";
        
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.NombreDestinatario));
        comando.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));
        comando.Parameters.Add(new SqliteParameter("@IdPresupuesto", presupuesto.IdPresupuesto));

        comando.ExecuteNonQuery();

        conexion.Close();
    }

    public void InsertarProductoYCantidad(int IdPresupuesto, int IdProducto, int Cantidad)
    {
        var sql = "INSERT INTO presupuestosDetalle (IdPresupuesto, IdProducto, Cantidad) VALUES (@IdPresupuesto, @IdProducto, @Cantidad)";

        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdPresupuesto", IdPresupuesto);
        comando.Parameters.AddWithValue("@IdProducto", IdProducto);
        comando.Parameters.AddWithValue("@Cantidad", Cantidad);

        comando.ExecuteNonQuery();
    }

    public void EliminarPresupuesto(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        // 1. Eliminar los detalles asociados
        var sqlDetalle = "DELETE FROM presupuestosDetalle WHERE IdPresupuesto = @id";
        using var comandoDetalle = new SqliteCommand(sqlDetalle, conexion);
        comandoDetalle.Parameters.Add(new SqliteParameter("@id", id));
        comandoDetalle.ExecuteNonQuery();

        // 2. Eliminar el presupuesto
        var sqlPresupuesto = "DELETE FROM presupuestos WHERE IdPresupuesto = @id";
        using var comandoPresupuesto = new SqliteCommand(sqlPresupuesto, conexion);
        comandoPresupuesto.Parameters.Add(new SqliteParameter("@id", id));
        comandoPresupuesto.ExecuteNonQuery();

        conexion.Close();
    }


    // Método auxiliar para cargar los detalles de un presupuesto (usado en GetById)
    private List<PresupuestosDetalle> ObtenerDetalles(int idPresupuesto)
    {
        var detalles = new List<PresupuestosDetalle>();
        var sql = "SELECT IdPresupuesto, IdProducto, Cantidad FROM presupuestosDetalle WHERE IdPresupuesto = @IdPresupuesto";

        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@IdPresupuesto", idPresupuesto));

        using var lector = comando.ExecuteReader();

        // Cargamos todos los productos de la BD de una vez para optimizar
        var todosLosProductos = productoRepo.ListarTodosLosProductos().ToDictionary(p => p.IdProducto);

        while (lector.Read())
        {
            int idProducto = lector.GetInt32(1);
                
            // Mapeo
            var detalle = new PresupuestosDetalle
            {
                // Buscamos el objeto Producto en el diccionario cargado previamente
                Producto = todosLosProductos.ContainsKey(idProducto) ? todosLosProductos[idProducto] : null,
                Cantidad = lector.GetInt32(2)
            };
                
            if (detalle.Producto != null)
            {
                detalles.Add(detalle);
            }
        }
        return detalles;
    }
}