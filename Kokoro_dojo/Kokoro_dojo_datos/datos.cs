using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kokoro_dojo_datos
{
    public partial class datos : Form
    {
        public datos(DataTable datos)
        {
        InitializeComponent();
        dgvListaAlumnos.DataSource = datos;
        }

    }
}
