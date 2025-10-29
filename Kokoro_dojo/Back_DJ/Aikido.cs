using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back_DJ
{
    public class Aikido
    {
        /// <summary>
        /// /pepe
        /// </summary>
        public DataTable AlumnosAikido { get; set; }

        public Aikido()
        {
            AlumnosAikido = new DataTable();
            AlumnosAikido.TableName = "Aikido";
            AlumnosAikido.Columns.Add("Nombre", typeof(string));
            AlumnosAikido.Columns.Add("Apellido", typeof(string));
            AlumnosAikido.Columns.Add("Edad", typeof(int));
            AlumnosAikido.Columns.Add("Obra Social", typeof(string));
            AlumnosAikido.Columns.Add("Celular", typeof(string));
            AlumnosAikido.Columns.Add("Familiar a cargo", typeof(string));
            CargarAikido();  
        }
        
        public void CargarAikido()
        {
            AlumnosAikido.Rows.Add("Ana", "Coronado", 22, "Swiss", "3519876543", "María López");
            AlumnosAikido.Rows.Add("Juan Pablo", "Cortez", 56, "Osde", "3519998887", "Carlos Pérez");
            AlumnosAikido.Rows.Add("Lucy", "Perez", 36, "Pami", "3515554443", "Laura Gómez");
            AlumnosAikido.Rows.Add("Sofia", "Ramirez", 29, "Swiss", "3519876543", "María López");
            AlumnosAikido.Rows.Add("Miguel", "Torres", 41, "Osde", "3519998887", "Carlos Pérez");
            AlumnosAikido.Rows.Add("Carlos", "Rojas", 45, "NN", "#515096007", "No tiene"); 
        }
    }
}
