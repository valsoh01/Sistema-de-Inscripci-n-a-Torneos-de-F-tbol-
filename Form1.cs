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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncerrar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿ESTAS SEGURO DE SALIR DEL PROGRAMA?", "CONFIRMAR SALIDA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        

        private void btniniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtusuario.Text;
            string contraseña = txtcontraseña.Text;

            if (usuario == "admin" && contraseña == "1234")
            {
                MessageBox.Show("BIENVENIDO AL SISTEMA");
                Inscripciones form1 = new Inscripciones();
                form1.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("USUARIO O CONTRASEÑA INCORRECTOS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
