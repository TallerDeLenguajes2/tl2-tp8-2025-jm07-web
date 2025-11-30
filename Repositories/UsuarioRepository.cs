using Microsoft.Data.Sqlite;
using tl2_tp8_2025_jm07_web.Models;
using tl2_tp8_2025_jm07_web.Interfaces; // Asume que la clase Usuario está en la carpeta Models

namespace tl2_tp8_2025_jm07_web.Repositories;

public class UsuarioRepository : IUserRepository
{
    // Cadena de conexión SQLite
    // Asegúrate de que esta ruta sea correcta para tu proyecto
    private readonly string cadenaConexion = "Data Source=DB/Tienda.db";

    // Lógica para conectar con la DB y buscar por user/pass.
    public Usuario GetUser(string usuario, string contrasenia)
    {
        Usuario user = null;

        //Consulta SQL que busca por Usuario Y Contrasena
        /const string sql = @"SELECT Id, Nombre, User, Pass, Rol
                            FROM Usuarios
                            WHERE User = @Usuario AND Pass = @Contrasenia";
                            
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();
        
        using var comando = new SqliteCommand(sql, conexion);
        
        // Se usan parámetros para prevenir inyección SQL
        comando.Parameters.AddWithValue("@Usuario", usuario);
        comando.Parameters.AddWithValue("@Contrasena", contrasenia);
        
        using var lector = comando.ExecuteReader();
        
        if (lector.Read())
        {
            // Si el lector encuentra una fila, el usuario existe y las credenciales son correctas
            user = new Usuario
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                User = lector.GetString(2),
                Pass = lector.GetString(3),
                Rol = lector.GetString(4)
            };
        }
        return user;
    }
}