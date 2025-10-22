using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_D4_g0r_1
{

        public class ExcepcionNoAsignadoPago: Exception
        {
            string mensaje = "Seleccione si el usuario esta al dia o no";
            public ExcepcionNoAsignadoPago(string mensaje)
            : base(mensaje) { }
        }

}
