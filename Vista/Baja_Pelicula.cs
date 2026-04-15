using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class Baja_Pelicula : Form
    {
        private Principal principal;

        public Baja_Pelicula()
        {
            InitializeComponent();
        }
        public Baja_Pelicula(Principal p)
        {
            InitializeComponent();
            principal = p;
        }
    }
}
