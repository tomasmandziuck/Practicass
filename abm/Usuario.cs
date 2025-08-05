using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abm
{
    public class Usuario
    {
        public string DNI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Categoria { get; set; }
        public string Deuda { get; set; }
        public string FechaNacimiento { get; set; }


        public Usuario(string linea)
        {
            string[] lines = linea.Split(',');
            this.DNI = lines[0];
            this.Nombre = lines[1];
            this.Apellido = lines[2];
            this.Categoria = lines[3];
            this.Deuda = lines[4];
            this.FechaNacimiento = lines[5];
        }

        public string GenerarRegistro() 
        {
            return $"{DNI},{Nombre},{Apellido},{Categoria},{Deuda},{FechaNacimiento}";
        }
    }
}
