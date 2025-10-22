using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityEjemplo
{
    public class Repositorio
    {
        public Repositorio() { }
        private AlumnoDbContext context = new AlumnoDbContext();
        public List<Alumno> GetAlumnos()
        {
            return context.Alumnos.ToList();
        }
        public void Agregar(Alumno a)
        {
            context.Alumnos.Add(a);
            context.SaveChanges();
        }
        public void Eliminar(Alumno a)
        {
            context.Alumnos.Remove(a);
            context.SaveChanges();
        }
        public void Modificar(Alumno a)
        {
            var original = context.Alumnos.Find(a.Id);
            if (original != null)
            {
                original.Nombre = a.Nombre;
                original.Nota = a.Nota;
                context.SaveChanges();
            }
        }
    }
}
