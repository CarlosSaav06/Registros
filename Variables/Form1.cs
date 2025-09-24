using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Registros.Dao;
using Registros.Modelos;

namespace Registros
{
    public partial class Form1 : Form
    {
        ProductoDao dao = new ProductoDao();

        public Form1()
        {
            InitializeComponent();
            LlenarGrid();
        }

        public void LlenarGrid()
        {
          this.dgvRegistros.DataSource = dao.VerCarrito();
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Producto prod = new Producto();
            prod.Nombre = tbNombre.Text.ToUpper();
            prod.Codigo = tbCodigo.Text.ToUpper();
            prod.Precio = double.Parse(tbPrecio.Text);
            prod.IVA = chkIVA.Checked;
            dao.Agregar(prod);
            LlenarGrid();
        }
    }
}
