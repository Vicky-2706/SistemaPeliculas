using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Globalization;
using Negocio;
using Entidad;

namespace Vista
{
    public partial class AgregarPelicula : Form
    {
        private Principal principal;
        private NegocioPelicula negocioPelicula = new NegocioPelicula();
        private NegocioGenero negocioGenero = new NegocioGenero();
        private NegocioCaja negocioCaja = new NegocioCaja();
        private HashSet<string> aux = new HashSet<string>();

        public AgregarPelicula() { InitializeComponent(); }

        public AgregarPelicula(Principal p)
        {
            InitializeComponent();
            principal = p;
        }

        private void AgregarPelicula_Load(object sender, EventArgs e)
        {
            lblUltimoId.Text = negocioPelicula.NuevoId();
            List<Genero> listaGeneros = negocioGenero.ObtenerGeneros();
            foreach(Genero g in listaGeneros)
            {
                clbGeneros.Items.Add(g);
            }

            List<Caja> listaCajas = negocioCaja.ObtenerTodas();
            cbCajas.Items.Add("Seleccione una opcion");
            foreach(Caja c in listaCajas)
            {
                cbCajas.Items.Add(c);
            }
            cbCajas.SelectedIndex = 0;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            ingresoActores();
        }

        private void txtActores_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                ingresoActores();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if(validarTxt(txtNombre) && !string.IsNullOrEmpty(lblActores.Text) && cbCajas.SelectedIndex!=0 && clbGeneros.CheckedItems.Count > 0)
            {
                // ID
                int id = int.Parse(lblUltimoId.Text);
                // NOMBRE
                string nombre = txtNombre.Text.Trim();
                nombre = char.ToUpper(nombre[0]) + nombre.Substring(1);
                // CAJA
                Caja caja = (Caja)cbCajas.SelectedItem;
                // ACTORES
                string actores = lblActores.Text;
                // GENEROS
                List<Genero> generos = new List<Genero>();
                foreach(Genero g in clbGeneros.CheckedItems)
                {
                    generos.Add(g);
                }
                for(int i=0; i<generos.Count; i++)
                {
                    Console.WriteLine(generos[i].getId());
                }

                if (negocioPelicula.InsertarPelicula(id, nombre, caja, actores, generos)) {
                    MessageBox.Show("La pelicula se agregó correctamente.", "Transacción finalizada");
                    if(negocioGenero.AgregarGenerosXPelicula(generos))
                    {
                        MessageBox.Show("Los generos se agregaron.", "Transacción finalizada");
                    }
                    else
                    {
                        MessageBox.Show("Los generos no pudieron agregarse.", "Atención");
                    }
                }
                else
                {
                    MessageBox.Show("La pelicula no pudo agregarse. Intente nuevamente", "Atención");
                }
            }
            else
            {
                MessageBox.Show("ALGO FALTÓ");
            }
        }

        private void SMIPeliculas_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AgregarPelicula_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Application.OpenForms.Count == 2)
            {
                principal.Show();
            }
        }


        //--//--//--//--//--//--//--//--//--//--/    VALIDACIONES    /--//--//--//--//--//--//--//--//--//-//

        private bool ingresoActores()
        {
            if (validarTxt(txtActores))
            {
                ValidarIngresoActores(aux, txtActores.Text.ToLower());

                txtActores.Text = "";
                return true;
            }
            else return false;
        }

        private bool validarTxt(TextBox txt)
        {
            if(txt.Text.Trim().Equals(""))
            {
                MessageBox.Show("INGRESE ALGO", "Atención");
                return false;
            }
            return true;
        }

        private void ValidarIngresoActores(HashSet<string> actores, string actor)
        {
            if (actores.Add(actor.Trim().Replace(" ", ""))) // Add devuelve false si ya existe
            {
                if (string.IsNullOrEmpty(lblActores.Text))
                {
                    lblActores.Text += Regex.Replace(txtActores.Text.Trim(), @"\s+", " ");
                    lblActores.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lblActores.Text);
                }
                else { 
                    lblActores.Text += ", " + Regex.Replace(txtActores.Text.Trim(), @"\s+", " ");
                    lblActores.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lblActores.Text);
                }
            }
            else
            {
                MessageBox.Show("ACTOR REPETIDO", "Atencion");
                txtActores.Text = "";
            }
        }

        private void SMIBPelicula_Click(object sender, EventArgs e)
        {
            Baja_Pelicula bp = new Baja_Pelicula();
            bp.Show();
            this.Close();
        }
    }
}
