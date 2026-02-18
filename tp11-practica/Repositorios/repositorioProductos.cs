using EspacioProductos;
using Microsoft.Data.Sqlite;
using SistemaVentas.Web.Interfaces;

namespace SistemaVentas.Web.Repositorios
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly string _cadenaConexion;

        // El constructor recibe el string que registramos en Program.cs
        public ProductoRepository(string connectionString)
        {
            _cadenaConexion = connectionString;
        }
        public void Create(Productos producto)
        {
            int filasAfectadas = 0;
            string createQuery = "INSERT INTO Productos (Descripcion, Precio) VALUES (@descripcion, @precio)";
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();

                using (var command = new SqliteCommand(createQuery, conecction))
                {
                    command.Parameters.AddWithValue("@descripcion", producto.Descripcion);
                    command.Parameters.AddWithValue("@precio", producto.Precio);
                    filasAfectadas = command.ExecuteNonQuery(); //Ejecuta el comando SQL en la base de datos pero no devuelve filas. Devuelve un int con la cantidad de filas afectadas

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas == 0)
                    {
                        throw new Exception("El producto no pudo ser creado.");
                    }
                }
                conecction.Close();
            }


        }

        public void Update(int id, Productos producto) //Modificar un Producto existente. (recibe un Id y un objeto Producto) 
        {
            int filasAfectadas = 0;
            string updateQuery = "UPDATE Productos SET Descripcion = @descripcion, Precio = @precio WHERE IdProducto = @id";
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();
                using (var command = new SqliteCommand(updateQuery, conecction))
                {
                    command.Parameters.AddWithValue("@descripcion", producto.Descripcion);
                    command.Parameters.AddWithValue("@precio", producto.Precio);
                    command.Parameters.AddWithValue("@id", id);
                    filasAfectadas = command.ExecuteNonQuery();

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas == 0)
                    {
                        throw new Exception("El Producto no pudo ser modificado.");
                    }
                }
                conecction.Close();

            }
        }

        public List<Productos> GetAll() //Listar todos los Productos registrados. (devuelve un List de Producto) 
        {
            List<Productos> productos = new List<Productos>(); //lista vacia
            string Getquery = "SELECT * FROM Productos";

            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();
                using (var command = new SqliteCommand(Getquery, conecction)) //ejecutador de la consulta de la base de datos
                using (var reader = command.ExecuteReader()) //Se usa cuando la consulta devuelve resultados, como un SELECT. Ejecuta la consulta SQL que tenés asociada al objeto command
                                                             //En este momento, la consulta se manda a la base de datos y reader contiene un cursor que apunta antes de la primera fila del resultado.
                {
                    while (reader.Read()) //Mueve el cursor a la siguiente fila del resultado. Devuelve true si hay otra fila para leer; false si no quedan más filas. Es decir: el while se repite una vez por cada fila devuelta por la consulta SQL.
                    {
                        var producto = new Productos
                        {
                            IdProducto = Convert.ToInt32(reader["IdProducto"]),
                            Descripcion = reader["Descripcion"].ToString(),
                            Precio = Convert.ToInt32(reader["Precio"])

                        };
                        productos.Add(producto);

                    }
                }
                conecction.Close();
            }
            //este metodo no depende de algo en particular y retornar una lista vacia es totalmente valido
            return productos;
        }

        public Productos GetById(int id) //Obtener detalles de un Productos por su ID. (recibe un Id y devuelve un Producto)
        {
            string Getquery = "SELECT IdProducto, Descripcion, Precio FROM Productos WHERE IdProducto = @id";
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();
                using (var command = new SqliteCommand(Getquery, conecction))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Productos
                            {
                                IdProducto = Convert.ToInt32(reader["idProducto"]),
                                Descripcion = reader["Descripcion"].ToString(),
                                Precio = Convert.ToInt32(reader["Precio"])

                            };
                        }
                        else
                        {
                            // REQUISITO TP 11: Lanzar excepción si no existe
                            throw new Exception($"El Producto con id {id} no existe en la base de datos.");
                        }
                    }

                }
                conecction.Close();
            }
            return null;
        }

        public bool Delete(int id)//Eliminar un Producto por ID
        {
            int filasAfectadas = 0;
            string deleteQuery = "DELETE FROM Productos WHERE IdProducto = @id";
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();
                using (var command = new SqliteCommand(deleteQuery, conecction))
                {
                    command.Parameters.AddWithValue("@id", id);
                    filasAfectadas = command.ExecuteNonQuery();

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas == 0)
                    {
                        throw new Exception("El producto no pudo ser eliminado.");
                    }

                    return filasAfectadas > 0;
                }
            }

        }


    }

}
