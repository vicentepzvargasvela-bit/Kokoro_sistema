using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back_DJ
{
    public class Inscriptos
    {

        public DataTable Registro { get; set; }

        public Inscriptos()
        {
            Registro = new DataTable();
            Registro.TableName = "Inscripto";
            Registro.Columns.Add("Nombre", typeof(string));
            Registro.Columns.Add("Apellido", typeof(string));
            Registro.Columns.Add("Edad", typeof(int));
            Registro.Columns.Add("Obra Social", typeof(string));
            Registro.Columns.Add("Celular" , typeof(string));
            Registro.Columns.Add("Familiar a cargo", typeof(string));

            AgregarInscripto();
        }
        private void AgregarInscripto()
        {
            if (System.IO.File.Exists("Inscripto.xml"))
            {
                Registro.ReadXml("Inscripto.xml");
            }                  
            
        }
        public void Insert(Alumnos alumno )
        {
            Registro.Rows.Add();
            int NuevoInscripto = Registro.Rows.Count - 1;
            Registro.Rows[NuevoInscripto]["Nombre"] = alumno.Nombre;
            Registro.Rows[NuevoInscripto]["Apellido"] = alumno.Apellido;
            Registro.Rows[NuevoInscripto]["Edad"] = alumno.Edad;
            Registro.Rows[NuevoInscripto]["Celular"] = alumno.Celular;
            Registro.Rows[NuevoInscripto]["Obra Social"] = alumno.ObraSocial;
            Registro.Rows[NuevoInscripto]["Familiar a cargo"] = alumno.FamiliarAcargo;
            Registro.WriteXml("Inscripto.xml");
        }
    }
}




