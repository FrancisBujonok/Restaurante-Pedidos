using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_Restaurante
{
    public partial class Form1 : Form
    {
        private List<Comida> carrito = new List<Comida>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //pasta
        {
            Comida LaCena = new Pasta("Ravioles", 1000, true);
            carrito.Add(LaCena);
            Comida OtraCena = new Pasta("Tallarines", 800, false);
            MessageBox.Show("Agregaste al carrito: " + OtraCena.nombre);
        }

        private void button2_Click(object sender, EventArgs e) //pescado
        {
            Comida LaCena = new Pescado("Merluza", 1200, "Blanco", true);
            carrito.Add(LaCena);
            MessageBox.Show("Agregaste al carrito: " + LaCena.nombre);
        }

        private void button3_Click(object sender, EventArgs e) //carne
        {
            //creo un obj carne, cualquiera, deberia tomar los datos de los textbox
            Comida LaCena = new Carne("Bife de chorizo", 1500, "Vaca", true);
            carrito.Add(LaCena);
            MessageBox.Show("Agregaste al carrito: " + LaCena.nombre);
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            bool TieneGlutenBandera = false;
            foreach (Comida comida in carrito)
            {
                
                if(comida.TieneGluten)
                {
                    TieneGlutenBandera = true;
                }
            }
            if (TieneGlutenBandera)
            {
                MessageBox.Show("Atención! el carrito tiene comida con gluten");
            }
        }
    }
}