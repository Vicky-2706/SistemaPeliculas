using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidad;
using Negocio;

namespace Vista
{
    public partial class Principal : Form
    {
        NegocioPelicula neg = new NegocioPelicula();

        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            CargarPeliculas();
        }

        public void CargarPeliculas()
        {
            grdPeliculas.DataSource = neg.ObtenerPeliculas();
            //grdPeliculas.DataBind();
        }

        public void ObtenerPeliculasPorGenero(int genero)
        {
            if (neg.ObtenerPeliculasPorGenero(genero) != null)
            {
                grdPeliculas.DataSource = neg.ObtenerPeliculasPorGenero(genero);
                //grdPeliculas.DataBind();
            }
            else
            {
                lblError.Text = "No se encontró";
            }
        }

        public void BusquedaPeliculas(string busqueda)
        {
            grdPeliculas.DataSource = neg.BuscarPeliculas(busqueda);
            
            if (neg.BuscarPeliculas(busqueda) == null)
            {
                //lblError.Text = "No se encontró";
            }
        }

        private void txtBusqueda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                BusquedaPeliculas(txtBusqueda.Text);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
                BusquedaPeliculas(txtBusqueda.Text);
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            BusquedaPeliculas(txtBusqueda.Text);
        }

        private void BtnComedia_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(1); }
        private void BtnCienciaFiccion_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(2);}
        private void BtnAccion_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(3); }
        private void BtnTerror_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(6); }
        private void BtnDrama_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(8); }
        private void BtnSuspenso_Click(object sender, EventArgs e) {ObtenerPeliculasPorGenero(10);}
        private void BtnRomance_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(18); }
        private void BtnInfantil_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(24); }
        private void BtnBelico_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(14); }
        private void BtnCrimen_Click(object sender, EventArgs e) { ObtenerPeliculasPorGenero(23); }
        private void BtnX_Click(object sender, EventArgs e) { CargarPeliculas(); }



        private void SMIPelicula_Click(object sender, EventArgs e)
        {
            AgregarPelicula ap = new AgregarPelicula(this);
            ap.Show();
            this.Hide();
        }

        private void SMIBPelicula_Click(object sender, EventArgs e)
        {
            Baja_Pelicula bp = new Baja_Pelicula(this);
            bp.Show();
            this.Hide();
        }

        private void SMIGeneros_Click(object sender, EventArgs e)
        {
            Generos g = new Generos(this);
            g.Show();
            this.Hide();
        }

        private void SMICaja_Click(object sender, EventArgs e)
        {
            Cajas c = new Cajas(this);
            c.Show();
            this.Hide();
        }
    }
}
