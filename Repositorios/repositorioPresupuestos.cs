using EspacioPresupuestoDetalle;
using EspacioPresupuestos;
using EspacioProductos;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Data.Sqlite;
using SQLitePCL;
public class PresupuestoRepository
{
    private string cadenaConexion = "Data Source = Tienda2.db";
    public void Create(Presupuestos presupuesto) //Crear un nuevo Presupuesto. (recibe un objeto Presupuesto)
    {
        string createQuery = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@nombreDestinatario, @fechaCreacion)";
        using (var conecction = new SqliteConnection(cadenaConexion))
        {
            conecction.Open();

            using (var command = new SqliteCommand(createQuery, conecction))
            {
                command.Parameters.AddWithValue("@nombreDestinatario", presupuesto.NombreDestinatario);
                command.Parameters.AddWithValue("@fechaCreacion", presupuesto.FechaCreacion);
                command.ExecuteNonQuery(); //Ejecuta el comando SQL en la base de datos pero no devuelve filas. Devuelve un int con la cantidad de filas afectadas
            }
            conecction.Close();
        }

    }

    public void Update(int idPresupuesto, int idProducto, int Cantidad) //Agregar un producto y una cantidad a un presupuesto (recibe un Id)
    {
        string query = @"INSERT INTO PresupuestoDetalle 
                         (IdPresupuesto, IdProducto, Cantidad)
                         VALUES (@IdPresupuesto, @IdProducto, @Cantidad)";

        using (var connection = new SqliteConnection(cadenaConexion))
        {
            connection.Open();
            using (var command = new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdPresupuesto", idPresupuesto);
                command.Parameters.AddWithValue("@IdProducto", idProducto);
                command.Parameters.AddWithValue("@Cantidad", Cantidad);

                command.ExecuteNonQuery();
            }
        }

    }

    public List<Presupuestos> Getall() //Listar todos los Presupuestos registrados. (devuelve un List de Presupuestos) 
    {
        List<Presupuestos> presupuestos = new List<Presupuestos>(); //lista vacia
        string Getquery = "SELECT * FROM Presupuestos";

        using (var conecction = new SqliteConnection(cadenaConexion))
        {
            conecction.Open();
            using (var command = new SqliteCommand(Getquery, conecction)) //ejecutador de la consulta de la base de datos
            using (var reader = command.ExecuteReader()) //Se usa cuando la consulta devuelve resultados, como un SELECT. Ejecuta la consulta SQL que tenés asociada al objeto command
                                                         //En este momento, la consulta se manda a la base de datos y reader contiene un cursor que apunta antes de la primera fila del resultado.
            {
                while (reader.Read()) //Mueve el cursor a la siguiente fila del resultado. Devuelve true si hay otra fila para leer; false si no quedan más filas. Es decir: el while se repite una vez por cada fila devuelta por la consulta SQL.
                {
                    var presupuesto = new Presupuestos
                    {
                        IdPresupuesto = Convert.ToInt32(reader["IdPresupuesto"]),
                        NombreDestinatario = reader["NombreDestinatario"].ToString(),
                        FechaCreacion = DateOnly.FromDateTime(Convert.ToDateTime(reader["FechaCreacion"]))

                    };
                    presupuestos.Add(presupuesto);

                }
            }
            conecction.Close();
        }
        return presupuestos;
    }

    public Presupuestos GetByld(int id) //Obtener detalles de un Presupuesto por su ID. (recibe un Id y devuelve un Presupuesto con sus productos y cantidades)
    {
        Presupuestos presupuesto = null;
        string Getquery = "SELECT IdPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos WHERE idPresupuesto = @id";
        string queryDetalle = @"
            SELECT d.idPresupuesto, d.idProducto, d.cantidad,
                   p.Descripcion, p.Precio
            FROM PresupuestosDetalle d
            JOIN Productos p ON p.idProducto = d.idProducto
            WHERE d.idPresupuesto = @id;";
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
                        presupuesto = new Presupuestos
                        {
                            IdPresupuesto = Convert.ToInt32(reader["IdPresupuesto"]),
                            NombreDestinatario = reader["NombreDestinatario"].ToString(),
                            FechaCreacion = DateOnly.FromDateTime(Convert.ToDateTime(reader["FechaCreacion"])),
                            Detalle = new List<PresupuestoDetalle>() //siempre inicializar lista
                        };
                    }
                }

            }
            // 2. Traer los productos asociados (detalle)
            using (var cmd = new SqliteCommand(queryDetalle, conecction))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var producto = new Productos
                        {
                            IdProducto = Convert.ToInt32(reader["idProducto"]),
                            Descripcion = reader["Descripcion"].ToString(),
                            Precio = Convert.ToInt32(reader["Precio"])
                        };

                        var det = new PresupuestoDetalle
                        {
                            idPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                            idProducto = producto.IdProducto,
                            Cantidad = Convert.ToInt32(reader["Cantidad"]),
                            producto = producto
                        };

                        presupuesto.Detalle.Add(det);
                    }
                }
            }
            conecction.Close();
        }
        return presupuesto;
    }

    public bool Delete(int id)//Eliminar un Presupuesto por ID
    {
        string deleteQuery = "DELETE FROM Presupuestos WHERE IdPresupuesto = @id";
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