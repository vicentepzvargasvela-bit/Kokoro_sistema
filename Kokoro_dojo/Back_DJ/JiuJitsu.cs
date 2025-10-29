using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back_DJ
{
    internal class JiuJitsu
    {
        public DataTable AlumnosJiuJitsu { get; set; }

        public JiuJitsu()
        {
            AlumnosJiuJitsu = new DataTable();
            AlumnosJiuJitsu.TableName = "Aikido";
            AlumnosJiuJitsu.Columns.Add("Nombre", typeof(string));
            AlumnosJiuJitsu.Columns.Add("Apellido", typeof(string));
            AlumnosJiuJitsu.Columns.Add("Edad", typeof(int));
            AlumnosJiuJitsu.Columns.Add("Obra Social", typeof(string));
            AlumnosJiuJitsu.Columns.Add("Celular", typeof(string));
            AlumnosJiuJitsu.Columns.Add("Familiar a cargo", typeof(string));
            CargarJiuJitsu();
        }

        public void CargarJiuJitsu()
        {
            AlumnosJiuJitsu.Rows.Add("Leonardo", "López", 30, "Swiss", "3519876543", "María López");
            AlumnosJiuJitsu.Rows.Add("Lucas", "Pérez", 28, "Osde", "3519998887", "Carlos Pérez");
            AlumnosJiuJitsu.Rows.Add("Mateo", "Gómez", 19, "Pami", "3515554443", "Laura Gómez"); 
            AlumnosJiuJitsu.Rows.Add("Facundo", "Sanchez", 39, "Swiss", "3519876543", "María López");
            AlumnosJiuJitsu.Rows.Add("Salma", "Ocampo", 27, "Osde", "3519998887", "Carlos Pérez");
            AlumnosJiuJitsu.Rows.Add("Alejandra", "Gómez", 19, "Pami", "3515554443", "Laura Gómez");
        }


    }
}
