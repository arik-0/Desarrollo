using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    public abstract class Cuenta
    {
        public string Codigo { get; private set; }
        public Cliente Titular { get; private set; }
        public decimal Saldo { get; protected set; }
        public List<Operacion> Operaciones { get; private set; }

        protected Cuenta(string codigo, Cliente titular)
        {
            if (titular == null) throw new ArgumentException("La cuenta debe tener un titular.");
            Codigo = codigo;
            Titular = titular;
            Saldo = 0;
            Operaciones = new List<Operacion>();
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0) throw new ArgumentException("El depósito debe ser mayor a 0.");
            Saldo += monto;
            Operaciones.Add(new Operacion("Depósito", monto));
        }

        public abstract void Extraer(decimal monto);
        public void CambiarTitular(Cliente nuevoTitular)
        {
            if (nuevoTitular == null) throw new ArgumentException("El titular no puede ser nulo.");
            Titular = nuevoTitular;
        }

        public override string ToString()
        {
            return $"{GetType().Name} {Codigo} - Titular: {Titular.NombreApellido} - Saldo: {Saldo}";
        }
    }
}
