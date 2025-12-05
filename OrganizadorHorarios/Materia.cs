using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorHorarios
{
    internal class Materia
    {
        public string Nombre { get; set; }
        public string Maestro { get; set; }
        public string Dia { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public int Duracion { get; set; } // en periodos de 50 minutos

        public override string ToString()
        {
            return $"{Nombre}\n{Maestro}";
        }
    }
}
