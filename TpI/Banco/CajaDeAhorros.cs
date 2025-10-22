using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{

    public class CajaDeAhorros : Cuenta
    {
        public decimal LimiteExtraccion { get; private set; }

        public CajaDeAhorros(string codigo, Cliente titular, decimal limiteExtraccion)
            : base(codigo, titular)
        {
            LimiteExtraccion = limiteExtraccion;
        }

        public override void Extraer(decimal monto)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo.");
            if (monto > Saldo) throw new InvalidOperationException("Fondos insuficientes.");
            if (monto > LimiteExtraccion) throw new InvalidOperationException("Supera el límite por extracción.");

            Saldo -= monto;
            Operaciones.Add(new Operacion("Extracción", monto));
        }
    }
}
