using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalPOO3_ValentinaSolis.Clases
{
    internal class CConexion
    {
        MySqlConnection conex = new MySqlConnection();
        static String Servidor = "localhost";
        static String bd = "BETPLAY";
        static String usuario = "root";
        static String password = "1001139878*";

        string cadenaConexion = "server=" + Servidor + ";" + "user id=" + usuario + ";" + "password=" + password + ";" + "database=" + bd + ";";

        public MySqlConnection establecerConexion()
        {
            try
            {
                conex.ConnectionString = cadenaConexion;
                conex.Open();
                MessageBox.Show("CONEXIÓN CORRECTA");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CONEXIÓN INCORRECTA, ERROR: " + ex.ToString());
            }
            return conex;

        }

        public void cerrarConexion()
        {
            if (conex != null && conex.State != System.Data.ConnectionState.Closed)
            {
                conex.Close();
            }
        }
    }
}
