using Entidades;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioCuenta
    {
        private static RepositorioCuenta _instancia;
        private RepositorioCuenta() { }

        public static RepositorioCuenta Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new RepositorioCuenta();
                return _instancia;
            }
        }

        public void Agregar(CuentaCorriente cuenta)
        {
            using (var context = new Context())
            {
                context.Cuentas.Add(cuenta);
                context.SaveChanges();
            }
        }

        public void Modificar(CuentaCorriente cuenta)
        {
            using (var context = new Context())
            {
                var existente = context.Cuentas.Find(cuenta.CuentaCorrienteId);
                if (existente != null)
                {
                    existente.Saldo = cuenta.Saldo;
                    existente.ClienteId = cuenta.ClienteId;
                    context.SaveChanges();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var context = new Context())
            {
                var cuenta = context.Cuentas.Find(id);
                if (cuenta != null)
                {
                    context.Cuentas.Remove(cuenta);
                    context.SaveChanges();
                }
            }
        }

        public CuentaCorriente ObtenerPorId(int id)
        {
            using (var context = new Context())
                return context.Cuentas.Find(id);
        }

        public List<CuentaCorriente> ObtenerTodas()
        {
            using (var context = new Context())
                return context.Cuentas.ToList();
        }
    }
}

