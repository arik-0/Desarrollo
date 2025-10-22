using Entidades;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladorLibro
    {
        private RepositorioLibros repoLibro;

        public ControladorLibro()
        {
            repoLibro = RepositorioLibros.Instancia;
        }

        public string AgregarLibro(Libro libro)
        {
            var libroExistente = repoLibro.ListarLibros()
                .FirstOrDefault(a => a.LibroId == libro.LibroId && a.ISBN.Equals(libro.ISBN, StringComparison.OrdinalIgnoreCase));
            if (libroExistente == null)
            {
                repoLibro.AgregarLibro(libro);
                return "Libro agregado";
            }
            return "El libro ya existe";
        }

        public IReadOnlyCollection<Libro> ListarLibro()
        {
            return repoLibro.ListarLibros();
        }

        public void ModificarLibro(Libro libro)
        {
            repoLibro.ModificarLibro(libro);
        }

        public void EliminarLibro(Libro libro)
        {
            repoLibro.EliminarLibro(libro);
        }
    }
}