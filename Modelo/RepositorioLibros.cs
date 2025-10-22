using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public sealed class RepositorioLibros
    {
        private static readonly RepositorioLibros instancia = new RepositorioLibros();
        public static RepositorioLibros Instancia
        {
            get { return instancia; }
        }
        private RepositorioLibros()
        {
        }
        public void AgregarLibro(Entidades.Libro libro)
        {
            using (var context = new Context())
            {
                context.Libros.Add(libro);
                context.SaveChanges();
            }
        }
        public void EliminarLibro(Entidades.Libro libro)
        {
            using (var context = new Context())
            {
                context.Libros.Remove(libro);
                context.SaveChanges();
            }
        }
        public void ModificarLibro(Entidades.Libro libro)
        {
            using (var context = new Context())
            {
                context.Libros.Update(libro);
                context.SaveChanges();
            }
        }
        public IReadOnlyCollection<Entidades.Libro> ListarLibros()
        {
            using (var context = new Context())
            {
                return context.Libros.ToList().AsReadOnly();
            }
        }

    }
}
