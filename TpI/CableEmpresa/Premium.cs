using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class Premium : Paquete
    {
        public Premium(string nombre, decimal precioBase) : base(nombre, precioBase) { }
        public override decimal CalcularPrecio() => PrecioBase * 1.2m;
    }
}
