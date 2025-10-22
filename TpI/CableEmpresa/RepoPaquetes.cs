using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class RepoPaquetes
    {
        private List<Paquete> paquetes = new List<Paquete>();
        public void Agregar(Paquete p) => paquetes.Add(p);
        public List<Paquete> Listar() => paquetes;
        public Paquete ObtenerPorNombre(string nombre) => paquetes.FirstOrDefault(p => p.Nombre == nombre);
    }
}
