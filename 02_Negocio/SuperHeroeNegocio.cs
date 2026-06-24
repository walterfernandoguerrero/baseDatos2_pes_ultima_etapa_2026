using _01_Entidades;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace _02_Negocio
{
    public class SuperHeroeNegocio
    {
        // Instanciamos nuestra clase de conexión que ya creamos antes
        private readonly ConexionDB conexion = new ConexionDB();


        public bool Insertar(SuperHeroe heroe)
        {
            // Usamos los métodos Abrir y Cerrar que armamos en ConexionDb
            MySqlCommand cmd = new MySqlCommand("sp_superheroes_insertar", conexion.AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                // El Nombre es obligatorio (No acepta null en la BD)
                cmd.Parameters.AddWithValue("p_nombre", heroe.Nombre);

                // Para los campos opcionales (Nullables): si en C# vienen null, mandamos DBNull.Value a MySQL
                cmd.Parameters.AddWithValue("p_editorial_id", (object)heroe.EditorialId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_fuerza", (object)heroe.Fuerza ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_velocidad", (object)heroe.Velocidad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_altura", (object)heroe.Altura ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_peso", (object)heroe.Peso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_peleas_ganadas", (object)heroe.PeleasGanadas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_url_imagen", (object)heroe.UrlImagen ?? DBNull.Value);

                // Al insertar un héroe nuevo, forzamos que el estado activo sea true (1)
                cmd.Parameters.AddWithValue("p_activo", true);

                // Ejecutamos la consulta. Retorna la cantidad de filas afectadas.
                int filasAfectadas = cmd.ExecuteNonQuery();

                // Si afectó más de 0 filas, significa que se insertó bien
                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al insertar: " + ex.Message);
            }
            finally
            {
                // El bloque finally se ejecuta SIEMPRE, garantizando que el canal quede cerrado
                conexion.CerrarConexion();
            }

        }

        public List<SuperHeroe> ListarActivos()
        {
            // Creamos la lista vacía que vamos a retornar
            List<SuperHeroe> lista = new List<SuperHeroe>();

            MySqlCommand cmd = new MySqlCommand("sp_superheroes_listar_activos", conexion.AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            // Usamos un MySqlDataReader que es ideal para leer filas hacia adelante de forma rápida
            MySqlDataReader reader = null;

            try
            {
                reader = cmd.ExecuteReader();

                // El ciclo while se ejecuta fila por fila mientras el reader encuentre datos
                while (reader.Read())
                {
                    // Creamos un objeto héroe "en blanco" usando el constructor vacío
                    SuperHeroe heroe = new SuperHeroe();

                    // Mapeamos los datos de la fila de la BD a las propiedades del objeto C#
                    heroe.Id = Convert.ToInt32(reader["id"]);
                    heroe.Nombre = reader["nombre"].ToString();
                    heroe.UrlImagen = reader["url_imagen"].ToString();
                    heroe.Activo = Convert.ToBoolean(reader["activo"]);

                    // ⚠ ¡Atención acá!: Validamos si los campos numéricos son NULL en la base de datos
                    heroe.EditorialId = reader["editorial_id"] != DBNull.Value ? (int?)Convert.ToInt32(reader["editorial_id"]) : null;
                    heroe.Fuerza = reader["fuerza"] != DBNull.Value ? (int?)Convert.ToInt32(reader["fuerza"]) : null;
                    heroe.Velocidad = reader["velocidad"] != DBNull.Value ? (int?)Convert.ToInt32(reader["velocidad"]) : null;
                    heroe.Altura = reader["altura"] != DBNull.Value ? (decimal?)Convert.ToDecimal(reader["altura"]) : null;
                    heroe.Peso = reader["peso"] != DBNull.Value ? (int?)Convert.ToInt32(reader["peso"]) : null;
                    heroe.PeleasGanadas = reader["peleas_ganadas"] != DBNull.Value ? (int?)Convert.ToInt32(reader["peleas_ganadas"]) : null;

                    // Agregamos el héroe ya cargado a nuestra lista
                    lista.Add(heroe);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al listar: " + ex.Message);
            }
            finally
            {
                // Cerramos el lector primero y luego la conexión general
                if (reader != null) reader.Close();
                conexion.CerrarConexion();
            }

            return lista;
        }

        public bool Modificar(SuperHeroe heroe)
        {
            // Usamos el método Abrir que armamos en ConexionDb y apuntamos al SP de modificar
            MySqlCommand cmd = new MySqlCommand("sp_superheroes_modificar", conexion.AbrirConexion());
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                // El ID es obligatorio para saber A QUIÉN vamos a modificar en el WHERE del SP
                cmd.Parameters.AddWithValue("p_id", heroe.Id);

                // El Nombre es obligatorio
                cmd.Parameters.AddWithValue("p_nombre", heroe.Nombre);

                // Campos opcionales (Nullables): si vienen null, mandamos DBNull.Value
                cmd.Parameters.AddWithValue("p_editorial_id", (object)heroe.EditorialId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_fuerza", (object)heroe.Fuerza ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_velocidad", (object)heroe.Velocidad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_altura", (object)heroe.Altura ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_peso", (object)heroe.Peso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_peleas_ganadas", (object)heroe.PeleasGanadas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_url_imagen", (object)heroe.UrlImagen ?? DBNull.Value);

                cmd.Parameters.AddWithValue("p_activo", true);

                // Ejecutamos la consulta. Retorna la cantidad de filas afectadas.
                int filasAfectadas = cmd.ExecuteNonQuery();

                // Si afectó más de 0 filas, significa que la modificación fue exitosa
                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de negocio al modificar: " + ex.Message);
            }
            finally
            {
                // Se ejecuta SIEMPRE para asegurar que la base de datos no quede colgada
                conexion.CerrarConexion();
            }
        }

    }
}
