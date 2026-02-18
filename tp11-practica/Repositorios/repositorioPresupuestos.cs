using EspacioPresupuestoDetalle;
using EspacioPresupuestos;
using EspacioProductos;
using Microsoft.Data.Sqlite;
using SistemaVentas.Web.Interfaces;

namespace SistemaVentas.Web.Repositorios
{
    public class PresupuestoRepository : IPresupuestoRepository
    {
        private readonly string _cadenaConexion;

        // El constructor recibe el string que registramos en Program.cs
        public PresupuestoRepository(string connectionString)
        {
            _cadenaConexion = connectionString;
        }

        public void Create(Presupuestos presupuesto) //Crear un nuevo Presupuesto. (recibe un objeto Presupuesto)
        {
            string createQuery = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@nombreDestinatario, @fechaCreacion)"; //@ previene inyecciones sql
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();

                using (var command = new SqliteCommand(createQuery, conecction))
                {
                    command.Parameters.AddWithValue("@nombreDestinatario", presupuesto.NombreDestinatario); //asigna los valores
                    command.Parameters.AddWithValue("@fechaCreacion", presupuesto.FechaCreacion);//asigna los valores
                    int filasAfectadas = command.ExecuteNonQuery(); //Ejecuta el comando SQL en la base de datos pero no devuelve filas. Devuelve un int con la cantidad de filas afectadas

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas <= 0)
                    {
                        throw new Exception("El presupuesto no pudo ser creado.");
                    }
                }
                conecction.Close();
            }



        }

        public void Edit(int id, Presupuestos presupuesto) //Modificar un presupuesto existente. (recibe un Id y un objeto presupuesto) 
        {
            string updateQuery = "UPDATE Presupuestos SET NombreDestinatario = @nombreDestinatario, FechaCreacion = @fechaCreacion WHERE IdPresupuesto = @id";
            using (var conecction = new SqliteConnection(_cadenaConexion))
            {
                conecction.Open();
                using (var command = new SqliteCommand(updateQuery, conecction))
                {
                    command.Parameters.AddWithValue("@nombreDestinatario", presupuesto.NombreDestinatario);

                    // CONVERSIÓN CRÍTICA: Asegura que SQLite guarde la fecha correctamente
                    command.Parameters.AddWithValue("@fechaCreacion", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue("@id", id);
                    int filasAfectadas = command.ExecuteNonQuery();

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas <= 0)
                    {
                        throw new Exception("El presupuesto no pudo ser editado.");
                    }
                }
                conecction.Close();

            }
        }

        public void Update(int idPresupuesto, int idProducto, int Cantidad) //Agregar un producto y una cantidad a un presupuesto (recibe un Id)
        {
            string query = @"INSERT INTO PresupuestosDetalle 
                         (IdPresupuesto, IdProducto, Cantidad)
                         VALUES (@IdPresupuesto, @IdProducto, @Cantidad)";

            using (var connection = new SqliteConnection(_cadenaConexion))
            {
                connection.Open();
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdPresupuesto", idPresupuesto);
                    command.Parameters.AddWithValue("@IdProducto", idProducto);
                    command.Parameters.AddWithValue("@Cantidad", Cantidad);

                    int filasAfectadas = command.ExecuteNonQuery();
                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas <= 0)
                    {
                        throw new Exception("No se pudo realizar lo solicitado");
                    }
                }
            }

        }

        public List<Presupuestos> GetAll() //Listar todos los Presupuestos registrados. (devuelve un List de Presupuestos) 
        {
            List<Presupuestos> presupuestos = new List<Presupuestos>(); //lista vacia
            string Getquery = "SELECT * FROM Presupuestos";

            using (var conecction = new SqliteConnection(_cadenaConexion))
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
                            IdPresupuesto = Convert.ToInt32(reader["IdPresupuesto"]), //dame lo que hay en la columna IdPresupuesto de la fila actual
                            NombreDestinatario = reader["NombreDestinatario"].ToString(),
                            FechaCreacion = DateOnly.Parse(reader["FechaCreacion"].ToString())

                        };
                        presupuestos.Add(presupuesto);

                    }
                }
                conecction.Close();
            }
            
            return presupuestos;
        }

        public Presupuestos GetById(int id)
        {
            Presupuestos presupuesto = null;
            using (var connection = new SqliteConnection(_cadenaConexion))
            {
                connection.Open();
                // 1. Buscamos el encabezado
                string queryPresupuesto = "SELECT * FROM Presupuestos WHERE IdPresupuesto = @id";
                using (var command = new SqliteCommand(queryPresupuesto, connection))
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
                                FechaCreacion = DateOnly.Parse(reader["FechaCreacion"].ToString()),
                                Detalle = new List<PresupuestoDetalle>() // Inicializamos la lista
                            };
                        }
                    }
                }

                // 2. Si el presupuesto existe, cargamos sus productos asociados (JOIN)
                if (presupuesto != null)
                {
                    string queryDetalles = @"SELECT d.Cantidad, p.IdProducto, p.Descripcion, p.Precio 
                                     FROM PresupuestosDetalle d 
                                     INNER JOIN Productos p ON d.IdProducto = p.IdProducto 
                                     WHERE d.IdPresupuesto = @id";

                    using (var command = new SqliteCommand(queryDetalles, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var detalle = new PresupuestoDetalle
                                {
                                    Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                    producto = new Productos
                                    {
                                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                        Descripcion = reader["Descripcion"].ToString(),
                                        Precio = Convert.ToInt32(reader["Precio"])
                                    }
                                };
                                presupuesto.Detalle.Add(detalle);
                            }
                        }
                    }
                }
                else
                {
                    // REQUISITO TP 11: Lanzar excepción si no existe
                    throw new Exception($"El presupuesto con id {id} no existe en la base de datos.");
                }
            }
            return presupuesto;
        }

        public bool Delete(int id)
        {
            using (var connection = new SqliteConnection(_cadenaConexion))
            {
                connection.Open();
                // 1. Borramos los detalles primero para evitar errores de clave foránea
                string deleteDetalle = "DELETE FROM PresupuestosDetalle WHERE IdPresupuesto = @id";
                using (var cmd1 = new SqliteCommand(deleteDetalle, connection))
                {
                    cmd1.Parameters.AddWithValue("@id", id);
                    cmd1.ExecuteNonQuery();
                }

                // 2. Ahora sí borramos el presupuesto
                string deletePresupuesto = "DELETE FROM Presupuestos WHERE IdPresupuesto = @id";
                using (var cmd2 = new SqliteCommand(deletePresupuesto, connection))
                {
                    cmd2.Parameters.AddWithValue("@id", id);
                    int filasAfectadas = cmd2.ExecuteNonQuery();

                    // REQUISITO TP 11: Lanzar excepción si no existe
                    if (filasAfectadas <= 0)
                    {
                        throw new Exception("El presupuesto no pudo ser eliminado.");
                    }

                    return filasAfectadas > 0;
                }
            }
        }


    }

}
