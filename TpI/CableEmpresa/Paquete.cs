using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public abstract class Paquete
    {
        public string Nombre { get; set; }
        public decimal PrecioBase { get; set; }
        public List<Canal> Canales { get; set; } = new List<Canal>();
        public Paquete(string nombre) { Nombre = nombre; PrecioBase = 100; }
        public Paquete(string nombre, decimal precioBase) { Nombre = nombre; PrecioBase = precioBase; }
        public void AgregarCanal(Canal c) => Canales.Add(c);
        public abstract decimal CalcularPrecio();
        public override string ToString() => $"{Nombre} - Precio: {CalcularPrecio():C}";
    }
}
