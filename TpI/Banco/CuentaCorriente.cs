using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    public class CuentaCorriente : Cuenta
    {
        public decimal DescubiertoMaximo { get; private set; }

        public CuentaCorriente(string codigo, Cliente titular, decimal descubiertoMaximo)
            : base(codigo, titular)
        {
            DescubiertoMaximo = descubiertoMaximo;
        }

        public override void Extraer(decimal monto)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo.");
            if (Saldo - monto < -DescubiertoMaximo)
                throw new InvalidOperationException("Supera el límite de descubierto.");

            Saldo -= monto;
            Operaciones.Add(new Operacion("Extracción", monto));
        }
    }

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

    }
}
