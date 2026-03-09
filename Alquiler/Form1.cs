using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Alquiler
{
    public partial class Form1 : Form
    {
        List<Propietario> listaPropietarios = new List<Propietario>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Guardar()
        {
            FileStream stream = new FileStream("Popietarios.txt", FileMode.Create, FileAccess.Write);
            StreamWriter writer = new StreamWriter(stream);
            foreach (var propietario in listaPropietarios)
            {
                writer.WriteLine(propietario.Nombre);
                writer.WriteLine(propietario.Apellido);
                writer.WriteLine(propietario.Dpi);
            }
            writer.Close();
        }

        private void buttonIngresar_1_Click(object sender, EventArgs e)
        {
            Propietario propietaro = new Propietario();
            propietaro.Nombre = textBoxNombre.Text;
            propietaro.Apellido = textBoxApellido.Text;
            propietaro.Dpi = Convert.ToInt16((numericUpDownDPI_1.Value));

            listaPropietarios.Add(propietaro);
             MessageBox.Show("Propietario ingresado correctamente");
        }
    }
}
