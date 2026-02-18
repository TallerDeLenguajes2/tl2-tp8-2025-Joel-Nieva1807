using Microsoft.Data.Sqlite; // Necesario para SQLite
using SistemaVentas.Web.Interfaces;
using SistemaVentas.Web.Models;
using System.Data;

namespace SistemaVentas.Web.Repositorios
{
    public class UsuarioRepository : IUserRepository
    {
        private readonly string _cadenaConexion;

        // El constructor recibe el string que registramos en Program.cs
        // Esto es vital para que funcione la Inyección de Dependencias después.
        public UsuarioRepository(string connectionString)
        {
            _cadenaConexion = connectionString;
        }

        public Usuario GetUser(string usuario, string password)
        {
            Usuario user = null;

            // Consulta SQL que busca por Usuario Y Contraseña
            // Nota: Asegúrate de que los nombres de columnas coincidan con tu BD
            const string sql = @"
                SELECT Id, Nombre, User, Pass, Rol 
                FROM Usuarios 
                WHERE User = @Usuario AND Pass = @Password";

            using (var conexion = new SqliteConnection(_cadenaConexion))
            {
                conexion.Open();

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    // Se usan parámetros para prevenir inyección SQL
                    comando.Parameters.AddWithValue("@Usuario", usuario);
                    comando.Parameters.AddWithValue("@Password", password);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Si el lector encuentra una fila, el usuario existe
                            user = new Usuario
                            {
                                Id = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                User = reader.GetString(2),
                                Pass = reader.GetString(3),
                                Rol = reader.GetString(4)
                            };
                        }
                    }
                }
            }

            

            return user;
        }
    }
}