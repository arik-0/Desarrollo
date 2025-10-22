using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class RepoClientes
    {
        private List<Cliente> clientes = new List<Cliente>();
        public void Agregar(Cliente c) => clientes.Add(c);
        public List<Cliente> Listar() => clientes;
        public Cliente ObtenerPorCodigo(int codigo) => clientes.FirstOrDefault(c => c.Codigo == codigo);
    }

}
