using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class Episodio
    {
        public string Nombre { get; set; }
        public int Duracion { get; set; } // minutos

        public Episodio(string nombre, int duracion)
        {
            Nombre = nombre;
            Duracion = duracion;
        }

        public override string ToString()
        {
            return $"{Nombre} ({Duracion} min)";
        }
    }
}
