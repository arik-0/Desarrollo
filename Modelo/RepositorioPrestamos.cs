using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public sealed class RepositorioPrestamos
    {
        private static readonly RepositorioPrestamos instancia = new RepositorioPrestamos();
        public static RepositorioPrestamos Instancia
        {
            get { return instancia; }
        }
        private RepositorioPrestamos()
        {
        }
        public void AgregarPrestamo(Entidades.Prestamo prestamo)
        {
            using (var context = new Context())
            {
                context.Prestamos.Add(prestamo);
                context.SaveChanges();
            }
        }
        public void EliminarPrestamo(Entidades.Prestamo prestamo)
        {
            using (var context = new Context())
            {
                context.Prestamos.Remove(prestamo);
                context.SaveChanges();
            }
        }
        public void ModificarPrestamo(Entidades.Prestamo prestamo)
        {
            using (var context = new Context())
            {
                context.Prestamos.Update(prestamo);
                context.SaveChanges();
            }
        }
        public IReadOnlyCollection<Entidades.Prestamo> ListarPrestamos()
        {
            using (var context = new Context())
            {
                return context.Prestamos.ToList().AsReadOnly();
            }
        }
    }
}
