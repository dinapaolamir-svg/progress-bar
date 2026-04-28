using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProgressBar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int contador = 0; //Inicializando variable para el uso del timer

        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (contador < 100)
            //{
            //contador++;
            //txtContador.Text = Convert.ToString(contador);
            //progressBar1.Value = contador;
            //progressBar1.Increment(1);

            //else
            //{
            //.Stop();}

            //La segunda forma de trabajo con el progressbar y el timer
            if(progressBar1.Value < 100) 
            {
                progressBar1.Increment(1);
                txtContador.Text = Convert.ToString(progressBar1.Value);
            }
            else
            {
                timer1.Stop();
            }
        }
    


        private void btnInicio_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
