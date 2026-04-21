using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar edad
            if (txtEdad.Text == "")
            {
                MessageBox.Show("Ingrese la edad");
                txtEdad.Focus();
                return;
            }

            int edad;
            if (!int.TryParse(txtEdad.Text, out edad) || edad < 12 || edad > 90)
            {
                MessageBox.Show("Edad inválida (12 - 90)");
                txtEdad.Focus();
                return;
            }

            // Validar membresía
            double total = 0;

            if (rbBasica.Checked)
                total = 300;
            else if (rbEstandar.Checked)
                total = 500;
            else if (rbPremium.Checked)
                total = 800;
            else
            {
                MessageBox.Show("Seleccione una membresía");
                return;
            }

            // Servicios adicionales
            if (chkAlberca.Checked)
                total += 80;

            if (chkEstacionamiento.Checked)
                total += 50;

            if (chkNutriologo.Checked)
                total += 100;

            if (chkGuardarropa.Checked)
                total += 40;

            // Descuento por edad
            if (edad >= 12 && edad <= 17)
                total *= 0.85;
            else if (edad >= 60)
                total *= 0.80;

            // Mostrar resultado (dos decimales)
            MessageBox.Show($"Total a pagar: ${total:F2}");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEdad.Clear();

            // Restaurar selección por defecto
            rbBasica.Checked = true;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkAlberca.Checked = false;
            chkEstacionamiento.Checked = false;
            chkNutriologo.Checked = false;
            chkGuardarropa.Checked = false;

            txtEdad.Focus();
        }
    }
}
