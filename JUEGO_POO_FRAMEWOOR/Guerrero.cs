namespace JUEGO_POO_FRAMEWOOR.Clases
{
    public class Guerrero : Personaje
    {
        // Stats según la guía: Vida 120, Ataque 15
        public Guerrero(string nombre) : base(nombre, 120, 15) { }

        // Aplicando override (Parte 4)
        public override int Atacar()
        {
            return Ataque + 5;
        }
    }
}