using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class Canal
    {
        public string Nombre { get; set; }
        public List<Serie> Series { get; set; } = new List<Serie>();
        public Canal(string nombre) => Nombre = nombre;
        public void AgregarSerie(Serie s) => Series.Add(s);
        public override string ToString() => $"{Nombre} ({Series.Count} series)";
    }

}
