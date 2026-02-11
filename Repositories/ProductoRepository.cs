using Microsoft.Data.Sqlite;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Interfaces;

namespace tl2_tp8_2025_jm07_web.Repositories;

public class ProductoRepository: IProductoRepository
{
    //Conexion con mi base de datos
    private readonly string _cadenaConexion; // = "Data Source=DB/Tienda.db;";

    // Constructor Síncrono (sin parámetros, necesario para la instanciación directa en el Controller)
    public ProductoRepository(string CadenaDeConexion)
    {
        _cadenaConexion = CadenaDeConexion;
    }

    public void CrearProducto(Producto producto)
    {
        try
        {
            using var conexion = new SqliteConnection(_cadenaConexion); 
            conexion.Open();
            
            var sql = $"INSERT INTO productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";
            using var comando = new SqliteCommand(sql, conexion);
            
            comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
            comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));
            
            comando.ExecuteNonQuery();
        }
        catch(Exception ex)
        {
            throw new Exception("Error al crear el producto", ex);
        }
    }

    public void ModificarProducto(Producto producto)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        string sql = "UPDATE productos SET Descripcion = @Descripcion, Precio = @Precio WHERE IdProducto = @IdProducto";
        using var comando = new SqliteCommand(sql, conexion);

        comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
        comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));
        comando.Parameters.Add(new SqliteParameter("@IdProducto", producto.IdProducto));

        int filasAfectadas = comando.ExecuteNonQuery();

        if (filasAfectadas == 0)
        {
            throw new Exception("No se puedo modificar el producto");
        }
    }

    public List<Producto> ListarTodosLosProductos()
    {
        var productos = new List<Producto>();
        
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        string sql = @"SELECT * FROM productos;";
        using var comando = new SqliteCommand(sql, conexion);

        using var lector = comando.ExecuteReader();
            
        while (lector.Read())
        {
            var p = new Producto
            {
                IdProducto = Convert.ToInt32(lector["IdProducto"]),
                Descripcion = lector["Descripcion"].ToString()!,
                Precio = Convert.ToInt32(lector["Precio"]),
            };
            productos.Add(p);
        }

        conexion.Close();
        return productos;
    }

    public Producto ObtenerPorId(int id)
    {
        Producto p = null;

        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        string sql = "SELECT * FROM productos WHERE IdProducto = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@id", id));

        using var lector = comando.ExecuteReader();

        if (!lector.Read())
        {
            throw new Exception("Producto Inexistente");
        }
 
        p = new Producto
        {
            IdProducto = Convert.ToInt32(lector["IdProducto"]),
            Descripcion = lector["Descripcion"].ToString()!,
            Precio = Convert.ToInt32(lector["Precio"]),
        };
        return p;    
    }

    public void EliminarProducto(int id)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        string sql = "DELETE FROM productos WHERE IdProducto = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@id", id));

        int filasAfectadas = comando.ExecuteNonQuery();

        if (filasAfectadas == 0)
        {
            throw new Exception($"No existe un producto con Id {id} para eliminar");
        }

        conexion.Close();
    }
}