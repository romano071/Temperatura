using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //if (string.IsNullorEmty(tbCelcius.Text))
            if (tbCelsius.Text != "" || tbFahrenheit.Text != "" || tbKelvin.Text != "")
            {
                MessageBox.Show("Inicio");
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {

                    MessageBox.Show("Celsius");
                    float Ce = float.Parse(tbCelsius.Text);
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    tbFahrenheit.Text = Fa.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbFahrenheit.Text))
                {
                    MessageBox.Show("Fahrenheit");
                    float Fa = float.Parse(tbFahrenheit.Text);
                    float Ce = (Fa - 32) *  5.0f / 9.0f;
                    tbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbKelvin.Text))
                {
                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce = Ke - 273;
                    tbCelsius.Text = Ce.ToString();
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    tbFahrenheit.Text = Fa.ToString();

                }
                else
                {
                    MessageBox.Show("Ingrese los valorers en los TextBox para el calculo de temperatura");
                }
            }
        }
        private void btnLompiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se Borrarron los valores del los TextBox");
            //tbCelcius.Text="0";
            //tbFahrenheit.Text="0";
            //tbKelvin.Text="0";
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();

        }
    }
}
