using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Excepciones
{
    public partial class FormExcepciones : Form
    {
        public FormExcepciones()
        {
            InitializeComponent();
        }

        private void btnDolares_Click(object sender, EventArgs e)
        {
            try
            {
                double dolares = Convert.ToDouble(txbCantidad.Text);
                MessageBox.Show("El cambio es " + (dolares / 18.29) + " Dolares.");
                txbCantidad.Clear();

            }
            catch (Exception ex)
            {
                txbCantidad.Clear();
                MessageBox.Show("Formato incorrecto. " + ex.Message);
            }
        }

        private void btnBolivares_Click(object sender, EventArgs e)
        {
            try
            {
                double bolivares = Convert.ToDouble(txbCantidad.Text);
                MessageBox.Show("El cambio es " + (bolivares / 0.10) + " Bolivares.");
                txbCantidad.Clear();
            }
            catch (Exception ex)
            {
                txbCantidad.Clear();
                MessageBox.Show("Formato incorrecto. " + ex.Message);
            }
        }

        private void btnYenes_Click(object sender, EventArgs e)
        {
            try
            {
                double yenes = Convert.ToDouble(txbCantidad.Text);
                MessageBox.Show("El cambio es " + (yenes / 0.12) + " Yenes.");
                txbCantidad.Clear();
            }
            catch (Exception ex)
            {
                txbCantidad.Clear();
                MessageBox.Show("Formato incorrecto. " + ex.Message);
            }
        }

        private void btnEuros_Click(object sender, EventArgs e)
        {
            try
            {
                double euros = Convert.ToDouble(txbCantidad.Text);
                MessageBox.Show("El cambio es " + (euros / 21.51) + " Euros.");
                txbCantidad.Clear();
            }
            catch (Exception ex)
            {
                txbCantidad.Clear();
                MessageBox.Show("Formato incorrecto. " + ex.Message);
            }
        }
    }
}
