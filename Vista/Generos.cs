using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Negocio;
using Entidad;

namespace Vista
{
    public partial class Generos : Form
    {
        private Principal principal;
        private NegocioGenero neg = new NegocioGenero();

        public Generos()
        {
            InitializeComponent();
        }
        public Generos(Principal p)
        {
            InitializeComponent();
            principal = p;
        }

        private void Generos_Load(object sender, EventArgs e)
        {
            CargarGeneros();
        }

        public void CargarGeneros()
        {
            grdGeneros.DataSource = neg.ObtenerTablaGeneros();
        }
    }
}
