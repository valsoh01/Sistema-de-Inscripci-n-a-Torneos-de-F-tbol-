using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalPOO3_ValentinaSolis.Clases
{
    internal class CInscripciones
    {
        private int resultado;

        public void guardarInscripciones(TextBox NombreEquipo, TextBox Ciudad, TextBox NumeroJugadores, TextBox DirectorTecnico, TextBox ValorInscripcion)
        {
            try
            {
                CConexion objetoconexion = new CConexion();
                var conexion = objetoconexion.establecerConexion();

                string query = "Insert into inscripciones2026 (NombreEquipo,Ciudad,NumeroJugadores,DirectorTecnico,ValorInscripcion) Values (@NombreEquipo,@Ciudad,@NumeroJugadores,@DirectorTecnico,@ValorInscripcion)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
               
                cmd.Parameters.AddWithValue("NombreEquipo", NombreEquipo.Text);
                cmd.Parameters.AddWithValue("Ciudad", Ciudad.Text);
                cmd.Parameters.AddWithValue("NumeroJugadores", Convert.ToInt32(NumeroJugadores.Text));
                cmd.Parameters.AddWithValue("DirectorTecnico", DirectorTecnico.Text);
                cmd.Parameters.AddWithValue("ValorInscripcion", Convert.ToInt32(ValorInscripcion.Text));
                cmd.ExecuteNonQuery();

                if (resultado> 0)
                {
                    MessageBox.Show("Equipo guardado correctamente.");
                }

                objetoconexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR AL GUARDAR EQUIPO " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void eliminarInscripcion(TextBox id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id.Text))
                {
                    MessageBox.Show("Selecciona una inscripción primero.");
                    return;
                }

                CConexion objetoconexion = new CConexion();
                var conexion = objetoconexion.establecerConexion();
                string query = "DELETE FROM inscripciones2026 WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@id", id.Text);
                cmd.ExecuteNonQuery();
                if (resultado > 0)
                    MessageBox.Show("Inscripción eliminada correctamente.");
                else
                    MessageBox.Show("No se encontró una inscripción con ese ID.");

                objetoconexion.cerrarConexion();

            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR AL ELMINIAR INSCRIPCIÓN: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void mostrarEquipos(DataGridView tablainscripciones2026)
        {
            try
            {
                CConexion objetoConexion = new CConexion(); string query = "Select * From inscripciones2026";
                tablainscripciones2026.DataSource = null;
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, objetoConexion.establecerConexion());
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                tablainscripciones2026.DataSource = dt;
                objetoConexion.cerrarConexion();

            }
            catch (Exception ex)
            {
                MessageBox.Show("EROR AL MOSTRAR EQUIPOS: " + ex.Message);
            }
        }
        public void modificarEquipos(TextBox id, TextBox NombreEquipo, TextBox Ciudad, TextBox NumeroJugadores, TextBox DirectorTecnico, TextBox ValorInscripcion)
        {
            try
            {
                CConexion objetoconexion = new CConexion();
                var conexion = objetoconexion.establecerConexion();
                string query = "UPDATE inscripciones2026 SET NombreEquipo=@NombreEquipo,Ciudad=@Ciudad,NumeroJugadores=@NumeroJugadores,DirectorTecnico=@DirectorTecnico,ValorInscripcion=@ValorInscripcion WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@id", id.Text);
                cmd.Parameters.AddWithValue("@NombreEquipo", NombreEquipo.Text);
                cmd.Parameters.AddWithValue("@Ciudad", Ciudad.Text);
                cmd.Parameters.AddWithValue("@NumeroJugadores", Convert.ToInt32(NumeroJugadores.Text));
                cmd.Parameters.AddWithValue("@DirectorTecnico", DirectorTecnico.Text);
                cmd.Parameters.AddWithValue("@ValorInscripcion", Convert.ToInt32(ValorInscripcion.Text));
                int resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    MessageBox.Show("Inscripción modificada correctamente.");
                else
                    MessageBox.Show("No se encontró una inscripción con ese ID.");

                objetoconexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR AL MODIFICAR INSCRIPCION: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void seleccionarInscripcion(DataGridViewRow filaSeleccionada, TextBox id, TextBox NombreEquipo, TextBox Ciudad, TextBox NumeroJugadores, TextBox DirectorTecnico, TextBox ValorInscripcion)
        {
            try
            {
                id.Text = filaSeleccionada.Cells["id"].Value.ToString();
                NombreEquipo.Text = filaSeleccionada.Cells["NombreEquipo"].Value.ToString();
                Ciudad.Text = filaSeleccionada.Cells["Ciudad"].Value.ToString();
                NumeroJugadores.Text = filaSeleccionada.Cells["NumeroJugadores"].Value.ToString();
                DirectorTecnico.Text = filaSeleccionada.Cells["DirectorTecnico"].Value.ToString();
                ValorInscripcion.Text = filaSeleccionada.Cells["ValorInscripcion"].Value.ToString();

            }
            catch (Exception)
            {
                MessageBox.Show("POR FAVOR SELECCIONE UNA FILA.", "SELECCION REQUERIDA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}