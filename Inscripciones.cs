using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalPOO3_ValentinaSolis
{
    public partial class Inscripciones : Form
    {
        public Inscripciones()
        {
            
            InitializeComponent();
            Clases.CInscripciones objetoinscripciones = new Clases.CInscripciones();
            objetoinscripciones.mostrarEquipos(dgvdatos);
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            Clases.CInscripciones objetoinscripciones = new Clases.CInscripciones();
            objetoinscripciones.guardarInscripciones(txtnombreequipo, txtciudad, txtnumerojugadores, txtdirector, txtvalor);
            objetoinscripciones.mostrarEquipos(dgvdatos);

        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            Clases.CInscripciones objetoinscripciones = new Clases.CInscripciones();
            objetoinscripciones.eliminarInscripcion(txtid);
            objetoinscripciones.mostrarEquipos(dgvdatos);
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            Clases.CInscripciones objetoinscripciones = new Clases.CInscripciones();
            objetoinscripciones.modificarEquipos(txtid, txtnombreequipo, txtciudad, txtnumerojugadores, txtdirector, txtvalor);
            objetoinscripciones.mostrarEquipos(dgvdatos);
        }

        private void btncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvdatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Clases.CInscripciones objetoinscripciones = new Clases.CInscripciones();
                DataGridViewRow fila = dgvdatos.Rows[e.RowIndex];
                objetoinscripciones.seleccionarInscripcion(fila, txtid, txtnombreequipo, txtciudad, txtnumerojugadores, txtdirector, txtvalor);
            }
        }
    }
}
