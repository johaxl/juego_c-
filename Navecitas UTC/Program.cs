using Navecitas_UTC;
using NaveEspacial;
using System.Drawing;
Ventana ventana;
Nave nave;
Enemigo enemigo1;
Enemigo enemigo2;
Enemigo enemigoBoss;
bool jugar = false;
bool bossFinal = false;
bool ejecucion = true;
void iniciar()
{
    ventana = new Ventana(170, 45, ConsoleColor.Black, new Point(5, 5), new Point(165, 40));
    ventana.marco();
    nave = new Nave(new Point(80, 30), ConsoleColor.DarkGreen, ventana);

    enemigo1 = new Enemigo(new Point(50, 10), ConsoleColor.Gray, ventana, TipoEnemigo.Normal,
        nave);
    enemigo2 = new Enemigo(new Point(20, 12), ConsoleColor.Red, ventana, TipoEnemigo.Normal,
        nave);
    enemigoBoss = new Enemigo(new Point(100, 10), ConsoleColor.Magenta, ventana, TipoEnemigo.Boss,
        nave);

    nave.Enemigos.Add(enemigo1);
    nave.Enemigos.Add(enemigo2);
    nave.Enemigos.Add(enemigoBoss);
}
void Reiniciar()
{
    Console.Clear();
    ventana.marco();

    nave.Vida = 100;
    nave.SobreCarga = 0;
    nave.BalaEspecial = 0;
    nave.Balas.Clear();

    enemigo1.Vida = 100;
    enemigo1.Vivo = true;
    enemigo2.Vida = 100;
    enemigo2.Vivo = true;
    enemigoBoss.Vida = 100;
    enemigoBoss.Vivo = true;
    enemigoBoss.PosicionesEnemigo.Clear();

    bossFinal = false;
}
void game()
{
    while (ejecucion)
    {
        ventana.Menu();
        ventana.Teclado(ref ejecucion, ref jugar);
        while (jugar)
        {
            if (!enemigo1.Vivo && !enemigo2.Vivo && !bossFinal)
            {
                bossFinal = true;
                ventana.Peligro();
            }
            if (bossFinal)
            {
                enemigoBoss.mover();
                enemigoBoss.Informacion(140);
            }
            else
            {
                enemigo1.mover();
                enemigo1.Informacion(100);
                enemigo2.mover();
                enemigo2.Informacion(120);
            }
            nave.mover(2);
            nave.disparar();
            if (nave.Vida <= 0)
            {
                jugar = false;
                nave.muerte();
                Reiniciar();
            }
            if (!enemigoBoss.Vivo)
            {
                jugar = false;
                Reiniciar();
            }

        }
    }


}
/*
Console.WriteLine(Console.LargestWindowHeight);

Console.WriteLine(Console.LargestWindowWidth);
*/
iniciar();
game();