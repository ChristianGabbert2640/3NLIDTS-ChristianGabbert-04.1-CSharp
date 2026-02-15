using System;
using System.IO;
using System.Windows.Forms;

namespace _3NLIDTS_ChristianGabbert_04._1_CSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text;
            string apellido = textBoxApellido.Text;
            string estatura = textBoxEstatura.Text;
            string edad = textBoxEdad.Text;
            string telefono = textBoxTelefono.Text;

            string sexo = "";
            if (radioHombre.Checked)
                sexo = "Hombre";
            else if (radioMujer.Checked)
                sexo = "Mujer";

            if (nombre == "" || apellido == "" || estatura == "" || edad == "" || telefono == "" || sexo == "")
            {
                MessageBox.Show("Completa todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ruta = "datos.txt";

            string contenido =
                "Nombre: " + nombre + Environment.NewLine +
                "Apellido: " + apellido + Environment.NewLine +
                "Estatura: " + estatura + Environment.NewLine +
                "Edad: " + edad + Environment.NewLine +
                "Telefono: " + telefono + Environment.NewLine +
                "Sexo: " + sexo + Environment.NewLine +
                "------------------------" + Environment.NewLine;

            File.AppendAllText(ruta, contenido);

            MessageBox.Show("Datos guardados correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBoxNombre.Clear();
            textBoxApellido.Clear();
            textBoxEstatura.Clear();
            textBoxEdad.Clear();
            textBoxTelefono.Clear();

            radioHombre.Checked = false;
            radioMujer.Checked = false;
        }
    }
}
