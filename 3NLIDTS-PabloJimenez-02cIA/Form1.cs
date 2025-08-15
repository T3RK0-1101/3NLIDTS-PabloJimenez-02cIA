using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_PabloJimenez_02cIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Obtener los valores de los campos de texto
            string nombre = txtNombre.Text;
            string edad = txtEdad.Text;
            string carrera = txtCarrera.Text;

            // Verificar si los campos no están vacíos
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(edad) || string.IsNullOrWhiteSpace(carrera))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Detener la ejecución si hay campos vacíos
            }

            // Construir la cadena de texto con la información
            string mensaje = $"Nombre: {nombre}\nEdad: {edad}\nCarrera: {carrera}";

            // Mostrar el mensaje en el RichTextBox
            rtbSalida.Text = mensaje;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Limpiar los campos de texto
            txtNombre.Clear();
            txtEdad.Clear();
            txtCarrera.Clear();
            rtbSalida.Clear(); // Limpiar el área de salida también
            txtNombre.Focus(); // Poner el cursor en el primer campo
        }
    }
}
