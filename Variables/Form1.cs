using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Variables
{
    public partial class Form1 : Form
    {
        String texto;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAmbito_Click(object sender, EventArgs e)
        {
            String texto = tbVariable.Text;
            lblTexto.Text = texto;
        }

       private void tbVariable_TextChanged(object sender, EventArgs e)
        {
            texto = tbVariable.Text;
            lblTexto.Text = texto;
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

      
    }
}
