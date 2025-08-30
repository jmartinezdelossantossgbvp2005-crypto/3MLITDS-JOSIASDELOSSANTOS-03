using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLITDS_JOSIASDELOSSANTOS_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       

            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                MessageBox.Show("Presiono el boton LIMPIAR");
                // txtCelcius.Text = "0.0";
                //txtFarenheit.Text = "0.0";
                //txtKelcin.Text = "0.0";

                txtCelcius.Clear();
                txtKelvin.Clear();
                txtFarenheit.Clear();

            }

            private void btnCalcular_Click(object sender, EventArgs e)
            {
                // MessageBox.Show("Presiono el boton CALCULAR");
                if (txtCelcius.Text != "" || txtFarenheit.Text != "" || txtKelvin.Text != "")
                {
                    //MessageBox.Show("Celcius");
                    if (!string.IsNullOrEmpty(txtCelcius.Text))
                    {
                        MessageBox.Show("Celcius");
                        float Ce = float.Parse(txtCelcius.Text); //Obtenemos el valor de los TXT
                        float Fa = (Ce * 9.0f / 5.0f) + 32;
                        txtFarenheit.Text = Fa.ToString();

                        float Ke = Ce + 273.15f;
                        txtKelvin.Text = Ke.ToString();
                    }
                    else if (!string.IsNullOrEmpty(txtFarenheit.Text))
                    {
                        MessageBox.Show("Farenheit");
                        float fa = float.Parse(txtFarenheit.Text);
                        float Ce = (fa - 32) * 5.0f / 9.0f;
                        txtCelcius.Text = Ce.ToString();
                        float Ke = Ce + 273.15f;
                        txtKelvin.Text = Ke.ToString();
                    }
                    else if (!string.IsNullOrEmpty(txtKelvin.Text))
                    {
                        MessageBox.Show("Kelvin");
                        float ke = float.Parse(txtKelvin.Text);
                        float Ce = (ke - 273.15f);
                        txtCelcius.Text = Ce.ToString();
                        float Fa = (Ce * 9.0f / 5.0f) + 32;
                        txtFarenheit.Text = Fa.ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Ingrese valores para el calculo de la temperatura");
                }
            }
        }
    }
   