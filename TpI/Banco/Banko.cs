using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    public class Banco
    {
        private List<Cliente> clientes = new List<Cliente>();
        private List<Cuenta> cuentas = new List<Cuenta>();

        public bool AgregarCliente(Cliente c)
        {
            if (clientes.Any(x => x.Dni == c.Dni)) return false; // DNI duplicado
            clientes.Add(c);
            return true;
        }

        public bool EliminarCliente(string dni)
        {
            var cli = clientes.FirstOrDefault(x => x.Dni == dni);
            if (cli == null) return false;
            if (cuentas.Any(x => x.Titular.Dni == dni)) return false; // no se puede eliminar si tiene cuentas
            clientes.Remove(cli);
            return true;
        }

        public Cliente BuscarCliente(string dni)
        {
            return clientes.FirstOrDefault(x => x.Dni == dni);
        }

        public bool ModificarCliente(string dni, string nuevoNombre, string nuevoTelefono, string nuevoEmail, DateTime nuevaFechaNac)
        {
            var cli = BuscarCliente(dni);
            if (cli == null) return false;

            if (string.IsNullOrWhiteSpace(nuevoNombre) || string.IsNullOrWhiteSpace(nuevoTelefono) || string.IsNullOrWhiteSpace(nuevoEmail))
                return false; 

            cli.NombreApellido = nuevoNombre;
            cli.Telefono = nuevoTelefono;
            cli.Email = nuevoEmail;
            cli.FechaNacimiento = nuevaFechaNac;

            return true;
        }
        public bool AgregarCuenta(Cuenta c)
        {
            if (cuentas.Any(x => x.Codigo == c.Codigo)) return false; // código único
            cuentas.Add(c);
            return true;
        }

        public bool EliminarCuenta(string codigo)
        {
            var cuenta = cuentas.FirstOrDefault(x => x.Codigo == codigo);
            if (cuenta == null) return false;
            if (cuenta.Saldo != 0) return false; // solo si saldo = 0
            cuentas.Remove(cuenta);
            return true;
        }

        public Cuenta BuscarCuenta(string codigo)
        {
            return cuentas.FirstOrDefault(x => x.Codigo == codigo);
        }

        public Cliente BuscarClientePorDni(string dni) => clientes.FirstOrDefault(c => c.Dni == dni);
        public List<Cliente> BuscarClientePorNombre(string nombre) =>
            clientes.Where(c => c.NombreApellido.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

        public Cuenta BuscarCuentaPorCodigo(string codigo) => cuentas.FirstOrDefault(c => c.Codigo == codigo);

        public List<Cliente> ListarClientes() => clientes;
        public List<Cuenta> ListarCuentas() => cuentas;
    }
}

