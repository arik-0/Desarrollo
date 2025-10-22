using Entidades;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class ControladorPrestamo
    {
        private RepositorioPrestamos repoPrestamos;

        public ControladorPrestamo()
        {
            repoPrestamos = RepositorioPrestamos.Instancia;
        }

        public string AgregarPrestamo(Prestamo prestamo)
        {
            var prestamoExistente = repoPrestamos.ListarPrestamos()
                .FirstOrDefault(a => a.PrestamoId == prestamo.PrestamoId);
            if (prestamoExistente == null)
            {
                repoPrestamos.AgregarPrestamo(prestamo);
                return "Prestamo agregado";
            }

            return "El Prestamo ha sido registrado";
        }

        public IReadOnlyCollection<Prestamo> ListarAutos()
        {
            return repoPrestamos.ListarPrestamos();
        }

        public void ModificarLibro(Prestamo prestamo)
        {
            repoPrestamos.ModificarPrestamo(prestamo);
        }

        public void EliminarAuto(Prestamo prestamo)
        {
            repoPrestamos.EliminarPrestamo(prestamo);
        }
    }
}
