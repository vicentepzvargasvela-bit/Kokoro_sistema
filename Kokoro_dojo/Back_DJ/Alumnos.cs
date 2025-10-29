using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back_DJ
{
    public class Alumnos
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public byte Edad { get; set; }
        public string ObraSocial { get; set; }
        public string Celular { get; set; }
        public string FamiliarAcargo { get; set; }

        public Alumnos(string nombre,
                       string apellido,    
                       string edad,
                       string obraSocial,
                       string celular,
                       string familiarAcargo)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = byte.Parse(edad.Trim());
            ObraSocial = obraSocial;
            Celular = celular;
            FamiliarAcargo = familiarAcargo;
        }

        public override string ToString()
        {
            return $"{Nombre} {Apellido}, {Edad} años, Obra Social: {ObraSocial}, Celular: {Celular}, Familiar a cargo: {FamiliarAcargo}";
        }
    }
}                     



