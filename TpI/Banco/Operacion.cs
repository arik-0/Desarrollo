using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1
{
    public class Operacion
    {
        public DateTime Fecha { get; private set; }
        public string Tipo { get; private set; }
        public decimal Monto { get; private set; }

        public Operacion(string tipo, decimal monto)
        {
            Fecha = DateTime.Now;
            Tipo = tipo;
            Monto = monto;
        }

        public override string ToString()
        {
            return $"{Fecha:dd/MM/yyyy HH:mm} - {Tipo} - Importe: {Monto:C}";
        }
    }
}
