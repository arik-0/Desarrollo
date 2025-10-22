using Entidades;
using Modelo;

namespace Controladora
{
    public class Controladora
    {
        private Repositorio repositorio = new Repositorio();

        private static Controladora instancia;
        public static Controladora Instancia
        {
            get
            {
                if(instancia == null) //si no existe una instancia de la clase Controladora, la crea
                {
                    return instancia = new Controladora();
                }

                return instancia; // si ya existe una instancia, la devuelve
            }
        }

        public IReadOnlyCollection<Partida> Listar()
        {
            return repositorio.Listar();
        }

        public string Agregar(Partida partida)
        {
            var fechaMayor = DateTime.Now < partida.Fecha;
            var cantidadJugadores = partida.Jugadores.Count();
            if (fechaMayor && cantidadJugadores==2) 
            {
                repositorio.Agregar(partida);
                return "Partida registrada";
            }
            return "Datos invalidos";
        }

        //Asocia un jugador a una partida
        public string AsignarJugador(Partida partida, Jugador jugador)
        {
            var existeJugador = partida.Jugadores.FirstOrDefault(x => x == jugador);
            var maximoJugadores = partida.Jugadores.Count();
            if(existeJugador == null && maximoJugadores < 2)
            {
                partida.Jugadores.Add(jugador);
                return "Jugador asociado";
            }

            return "No se pudo asociar el jugador";
        }
    }
}
