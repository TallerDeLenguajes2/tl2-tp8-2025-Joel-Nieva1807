using EspacioProductos;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Data.Sqlite;
using SQLitePCL;


public class ProductoRepository
{
    private string cadenaConexion = @"Data Source=C:\Users\nieva\Documents\practica_Taller_2\tp8\tl2-tp8-2025-Joel-Nieva1807\Tienda.db";

    public void Create(Productos producto)
    {
        string createQuery = "INSERT INTO Productos (Descripcion, Precio) VALUES (@descripcion, @precio)";
        using (var conecction = new SqliteConnection(cadenaConexion))
        {
            conecction.Open();

            using (var command = new SqliteCommand(createQuery, conecction))
            {
                command.Parameters.AddWithValue("@descripcion", producto.Descripcion);
                command.Parameters.AddWithValue("@precio", producto.Precio);
                command.ExecuteNonQuery(); //Ejecuta el comando SQL en la base de datos pero no devuelve filas. Devuelve un int con la cantidad de filas afectadas
            }
            conecction.Close();
        }


    }

    public void Update(int id, Productos producto) //Modificar un Producto existente. (recibe un Id y un objeto Producto) 
    {
        string updateQuery = "UPDATE Productos SET Descripcion = @descripcion, Precio = @precio WHERE idProducto = @id";
        using (var conecction = new SqliteConnection(cadenaConexion))
        {
            conecction.Open();
            using (var command = new SqliteCommand(updateQuery, conecction))
            {
                command.Parameters.AddWithValue("@descripcion", producto.Descripcion);
                command.Parameters.AddWithValue("@precio", producto.Precio);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
            conecction.Close();
            
        }
    }

    public List<Productos> Getall() //Listar todos los Productos registrados. (devuelve un List de Producto) 
    {
        List<Productos> productos = new List<Productos>(); //lista vacia
        string Getquery = "SELECT * FROM Productos";

        using (var conecction = new SqliteConnection(cadenaConexion))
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
                        IdProducto = Convert.ToInt32(reader["idProducto"]),
                        Descripcion = reader["Descripcion"].ToString(),
                        Precio = Convert.ToInt32(reader["Precio"])

                    };
                    productos.Add(producto);

                }
            }
            conecction.Close();
        }
        return productos;
    }

    public Productos GetByld(int id) //Obtener detalles de un Productos por su ID. (recibe un Id y devuelve un Producto)
    {
        string Getquery = "SELECT idProducto, Descripcion, Precio FROM Productos WHERE idProducto = @id";
        using (var conecction = new SqliteConnection(cadenaConexion))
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
                }

            }
            conecction.Close();
        }
        return null;
    }

    public bool Delete(int id)//Eliminar un Producto por ID
    {
        string deleteQuery = "DELETE FROM Productos WHERE idProducto = @id";
        using (var conecction = new SqliteConnection(cadenaConexion))
        {
            conecction.Open();
            using (var command = new SqliteCommand(deleteQuery, conecction))
            {
                command.Parameters.AddWithValue("@id", id);
                int cantidadFilasAfectadas = command.ExecuteNonQuery();
                return cantidadFilasAfectadas > 0;
            }
        }
  
    }


}