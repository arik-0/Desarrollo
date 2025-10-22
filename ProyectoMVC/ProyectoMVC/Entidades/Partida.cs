namespace Entidades
{
    public class Partida
    {
        public int PartidaId { get; set; }
        
        public DateTime Fecha { get; set; }
        public List<Jugador> Jugadores {  get; set; }

    }
}
