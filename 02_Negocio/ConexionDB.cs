using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace _02_Negocio
{
    public class ConexionDB
    {

        // Recordá cambiar los "tu_..." por tus credenciales reales de la nube
        // generico  private readonly string cadenaConexion = "Server=tu_host_clever;Database=tu_base_datos;Uid=tu_usuario;Pwd=tu_contraseña;SSL Mode=Required;";

        /*string cadenaConexion = "server=localhost;database" +
                    "=PracticaMySQL;" +
                    "Uid=root;" +
                    "pwd=root";*/


        private readonly string cadenaConexion = "server = buanimrrdg8ek7ko4ugg-mysql.services.clever-cloud.com;" +
                    "database=buanimrrdg8ek7ko4ugg;" +
                    "Uid=uxcms5z3rrw3dcu1;" +
                    "pwd=MYQU4BmPg507tNTqXEMF";

        // 2. El objeto de conexión que se mantendrá en memoria de forma privada
        private MySqlConnection conexion;

        // Constructor de la clase: inicializa el objeto con la cadena
        public ConexionDB()
        {
            conexion = new MySqlConnection(cadenaConexion);
        }

        // ==========================================
        // 🟢 MÉTODO 1: ABRIR LA CONEXIÓN
        // ==========================================
        public MySqlConnection AbrirConexion()
        {
            try
            {
                // Validamos: Si la conexión está cerrada, la abrimos
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
            }
            catch (MySqlException ex)
            {
                // Si rebota contra Clever Cloud (ej: sin internet o datos mal puestos) salta acá
                throw new Exception("Error crítico al intentar conectar con la nube: " + ex.Message);
            }

            return conexion;
        }

        // ==========================================
        // 🔴 MÉTODO 2: CERRAR LA CONEXIÓN
        // ==========================================
        public void CerrarConexion()
        {
            try
            {
                // Validamos: Si la conexión quedó abierta, la cerramos para liberar el canal en Clever Cloud
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al intentar cerrar la conexión: " + ex.Message);
            }
        }
    }
}
