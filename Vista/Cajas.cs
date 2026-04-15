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
    public partial class Cajas : Form
    {
        private Principal Principal;

        public Cajas()
        {
            InitializeComponent();
        }

        public Cajas(Principal p)
        {
            InitializeComponent();
            Principal = p;
        }
    }
}
