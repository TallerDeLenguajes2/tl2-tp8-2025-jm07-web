using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using tl2_tp8_2025_jm07_web.Models;

namespace tl2_tp8_2025_jm07_web.Repositories;

public class PresupuestosRepository
{
    //Conexion con mi base de datos
    private string cadenaConexion = "Data Source=DB/Tienda.db;";

    public void CrearPresupuesto(Presupuestos presupuesto)
    {
        var sql = $"INSERT INTO presupuestos (NombreDestinatario, FechaCreacion) VALUES (@NombreDestinatario, @FechaCreacion)";
        using (SqliteConnection conexion = new SqliteConnection(cadenaConexion))
        {
            conexion.Open();
            var comando = new SqliteCommand(sql, conexion);

            comando.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.nombreDestinatario));
            comando.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));

            comando.ExecuteNonQuery();

            conexion.Close();
        }
    }

    public List<Presupuestos> ListarTodosLosPresupuestos()
    {
        var presupuestos = new List<Presupuestos>();
        
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql1 = @"SELECT * FROM presupuestos;";
        using var comando1 = new SqliteCommand(sql1, conexion);

        using var lector1 = comando1.ExecuteReader();

        while (lector1.Read())
        {
            var p = new Presupuestos
            {
                IdPresupuesto = Convert.ToInt32(lector1["IdPresupuesto"]),
                nombreDestinatario = lector1["NombreDestinatario"].ToString()!,
                FechaCreacion = lector1["FechaCreacion"].ToString()!,
                detalle = new List<PresupuestosDetalle>()
            };
            presupuestos.Add(p);
        }
        lector1.Close();

        foreach (var presupuesto in presupuestos)
        {
            string sql2 = @"SELECT pd.Cantidad, pr.IdProducto, pr.Descripcion, pr.Precio
                FROM presupuestosDetalle pd
                INNER JOIN productos pr ON pd.IdProducto = pr.IdProducto
                WHERE pd.IdPresupuesto = @IdPresupuesto";

            using var comando2 = new SqliteCommand(sql2, conexion);
            comando2.Parameters.Add(new SqliteParameter("@IdPresupuesto", presupuesto.IdPresupuesto));

            using var lector2 = comando2.ExecuteReader();

            while (lector2.Read())
            {
                var producto = new Producto
                {
                    idProducto = Convert.ToInt32(lector2["IdProducto"]),
                    descripcion = lector2["Descripcion"].ToString(),
                    precio = Convert.ToDecimal(lector2["Precio"])
                };

                var detalle = new PresupuestosDetalle
                {
                    producto = producto,
                    cantidad = Convert.ToInt32(lector2["Cantidad"])
                };

                presupuesto.detalle.Add(detalle);
            }
            lector2.Close();
        }
        
        conexion.Close();
        return presupuestos;
    }

    public Presupuestos? ObtenerPorId(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql1 = "SELECT * FROM presupuestos WHERE IdPresupuesto = @id";

        using var comando1 = new SqliteCommand(sql1, conexion);
        comando1.Parameters.Add(new SqliteParameter("@id", id));

        using var lector1 = comando1.ExecuteReader();

        if (!lector1.Read())
        {
            conexion.Close();
            return null;
        }

        var p = new Presupuestos
        {
            IdPresupuesto = Convert.ToInt32(lector1["IdPresupuesto"]),
            nombreDestinatario = lector1["NombreDestinatario"].ToString()!,
            FechaCreacion = lector1["FechaCreacion"].ToString()!,
            detalle = new List<PresupuestosDetalle>()
        };

        lector1.Close();

        string sql2= @"SELECT pd.Cantidad, pr.IdProducto, pr.Descripcion, pr.Precio
            FROM presupuestosDetalle pd
            INNER JOIN productos pr ON pd.IdProducto = pr.IdProducto
            WHERE pd.IdPresupuesto = @id";

        using var comando2 = new SqliteCommand(sql2, conexion);
        comando2.Parameters.Add(new SqliteParameter("@id", id));

        using var lector2 = comando2.ExecuteReader();

        while (lector2.Read())
        {
            var producto = new Producto
            {
                idProducto = Convert.ToInt32(lector2["IdProducto"]),
                descripcion = lector2["Descripcion"].ToString(),
                precio = Convert.ToDecimal(lector2["Precio"])
            };

            var detalle = new PresupuestosDetalle
            {
                producto = producto,
                cantidad = Convert.ToInt32(lector2["Cantidad"])
            };

            p.detalle.Add(detalle);
        }
        lector2.Close();
        
        conexion.Close();
        return p;
    }

    public void ModificarPresupuesto(int id, Presupuestos presupuesto)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql = "UPDATE presupuestos SET NombreDestinatario = @NombreDestinatario, FechaCreacion = @FechaCreacion WHERE IdPresupuesto = @IdPresupuesto";
        using var comando = new SqliteCommand(sql, conexion);

        comando.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.nombreDestinatario));
        comando.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));
        comando.Parameters.Add(new SqliteParameter("@IdPresupuesto", id));

        comando.ExecuteNonQuery();

        conexion.Close();
    }

    public bool InsertarProductoYCantidadEnPresupuesto(int id, int idProd, int cantidad)
    {
        if (cantidad <= 0)
        {
            return false;
        }
        
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        bool existeProducto = false;
        bool existePresupuesto = false;

        //Verifico si existe el producto con el idProd
        string sql1 = "SELECT * FROM productos WHERE IdProducto = @idProd";

        using var comando1 = new SqliteCommand(sql1, conexion);
        comando1.Parameters.Add(new SqliteParameter("@idProd", idProd));

        using var lector1 = comando1.ExecuteReader();

        if (lector1.Read())
        {
            existeProducto = true;
        }

        //Verifico si existe el presupuesto con el id ingresado
        string sql2 = "SELECT * FROM presupuestos WHERE IdPresupuesto = @id";

        using var comando2 = new SqliteCommand(sql2, conexion);
        comando2.Parameters.Add(new SqliteParameter("@id", id));

        using var lector2 = comando2.ExecuteReader();

        if (lector2.Read())
        {
            existePresupuesto = true;
        }

        //S no existe el producto y el presupuesto retorno falso
        if (!existeProducto || !existePresupuesto)
        {
            return false;
        }

        // Verifico si ya existe el mismo producto en el presupuesto
        bool yaExiste = false;
        string sqlExiste = @"SELECT 1 
                            FROM presupuestosDetalle 
                            WHERE IdPresupuesto = @idPresupuesto AND IdProducto = @idProducto LIMIT 1";

        using var comando3 = new SqliteCommand(sqlExiste, conexion);
        comando3.Parameters.Add(new SqliteParameter("@idPresupuesto", id));
        comando3.Parameters.Add(new SqliteParameter("@idProducto", idProd));
            
        using var lector3 = comando3.ExecuteReader();
        yaExiste = lector3.Read(); // true si encontró al menos una fila

        // Actualizo o inserto según corresponda
        if (yaExiste)
        {
            string sqlUpdate = @"UPDATE presupuestosDetalle 
                             SET Cantidad = Cantidad + @Cantidad 
                             WHERE IdPresupuesto = @idPresupuesto AND IdProducto = @idProducto";
            using var comandoUpdate = new SqliteCommand(sqlUpdate, conexion);
            
            comandoUpdate.Parameters.Add(new SqliteParameter("@Cantidad", cantidad));
            comandoUpdate.Parameters.Add(new SqliteParameter("@idPresupuesto", id));
            comandoUpdate.Parameters.Add(new SqliteParameter("@idProducto", idProd));
            int filas = comandoUpdate.ExecuteNonQuery();
            
            return filas > 0;
        }
        else
        {
            string sqlInsert = @"INSERT INTO presupuestosDetalle (IdPresupuesto, IdProducto, Cantidad)
                             VALUES (@idPresupuesto, @idProducto, @Cantidad)";
            using var comandoInsert = new SqliteCommand(sqlInsert, conexion);
            
            comandoInsert.Parameters.Add(new SqliteParameter("@idPresupuesto", id));
            comandoInsert.Parameters.Add(new SqliteParameter("@idProducto", idProd));
            comandoInsert.Parameters.Add(new SqliteParameter("@Cantidad", cantidad));
            
            int filas = comandoInsert.ExecuteNonQuery();
            return filas > 0;
        }
    }

    public bool EliminarPresupuesto(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        string sql = "DELETE FROM presupuestos WHERE IdPresupuesto = @id";

        using var comando = new SqliteCommand(sql, conexion);

        comando.Parameters.Add(new SqliteParameter("@id", id));

        int filasAfectadas = comando.ExecuteNonQuery();

        conexion.Close();

        return filasAfectadas > 0;
    }
}