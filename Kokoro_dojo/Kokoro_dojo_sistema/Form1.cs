using Back_DJ;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kokoro_dojo_sistema
{
    public partial class Kokorodj : Form
    {
        private Inscriptos Inscriptos = new Inscriptos();
        public Kokorodj()
        {
            InitializeComponent();
            dgvRegistro.DataSource = Inscriptos.Registro;
        }
    
        private void button2_Click(object sender, EventArgs e)
        {

            if (txtNombre.Text == "" || txtEdad.Text == "" || txtApellido.Text == "" || txtObraSocial.Text == "" || txtCelular.Text == "" || txtFamiliar.Text == "" )
            {
                MessageBox.Show("Faltan campos a completar.");
            }
            else
            {
                Alumnos alumno = new Alumnos(txtNombre.Text,
                                        txtApellido.Text,
                                        txtEdad.Text,
                                        txtObraSocial.Text,
                                        txtCelular.Text,
                                        txtFamiliar.Text);
                Inscriptos.Insert(alumno);
                dgvRegistro.DataSource = null;
                dgvRegistro.DataSource = Inscriptos.Registro;

                MessageBox.Show("Inscripcion exitosa 👍 ");
            }
            if (txtNombre.Text != "" || txtEdad.Text != "" || txtApellido.Text != "" || txtObraSocial.Text != "" || txtCelular.Text != "" || txtFamiliar.Text != "")
            {
                txtNombre.Clear();
                txtApellido.Clear();
                txtEdad.Clear();
                txtObraSocial.Clear();
                txtCelular.Clear();
                txtFamiliar.Clear();
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            Inscriptos.Registro.Clear();
            dgvRegistro.DataSource = null;
            dgvRegistro.Rows.Clear();
            txtDisciplina.Clear();
            Inscriptos.Registro.WriteXml("Inscripto.xml");
            MessageBox.Show("Datos eliminados correctamente.");
        }

        private void btnPlanilla_Click(object sender, EventArgs e)
        {
           string disciplina = txtDisciplina.Text;
              Aikido aikido = new Aikido();
              dgvRegistro.DataSource = aikido.AlumnosAikido;
            if (disciplina == "")
            {

                dgvRegistro.DataSource= null;
                MessageBox.Show("Ingrese una disciplina.");
            }
           
            /*/JiuJitsu jiujitsu = new JiuJitsu();
            dgvRegistro.DataSource = jiujitsu.AlumnosJiuJitsu;
            MessageBox.Show("Mostrando alumnos de Jiu Jitsu.");
            if (disciplina == "") 
            {
             MessageBox.Show("Ingrese una disciplina para ver la planilla.");
            }*/
        }


        private void txtEdad_TextChanged(object sender, EventArgs e)
        {
            // Parse the text from txtEdad to an integer and validate the value
            if (byte.TryParse(txtEdad.Text, out byte edad))
            {
                if (edad > 110)
                {
                    MessageBox.Show("La edad no puede ser mayor a 110.");
                }
            }
        }
        private void dgvRegistro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { 
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }
    }
}

