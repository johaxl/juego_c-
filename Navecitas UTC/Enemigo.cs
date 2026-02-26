using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Navecitas_UTC;

namespace NaveEspacial
{
    public enum TipoEnemigo
    {
        Normal, Boss, Menu
    }
    internal class Enemigo
    {
        enum Direccion
        {
            Derecha, Izquierda, Arriba, Abajo
        }

        public bool Vivo { get; set; }
        public float Vida { get; set; }
        public Point Posicion { get; set; }
        public Ventana VentanaC { get; set; }
        public ConsoleColor Color { get; set; }
        public TipoEnemigo TipoEnemigoE { get; set; }
        public List<Point> PosicionesEnemigo { get; set; }
        public List<Bala> Balas { get; set; }
        public Nave NaveC { get; set; }

        private Direccion _direccion;
        private DateTime _tiempoDireccion;
        private float _tiempoDireccionAleatorio;

        private DateTime _tiempoMovimiento;

        private DateTime _tiempoDisparo;
        private float _tiempoDisparoAleatorio;

        public Enemigo(Point posicion, ConsoleColor color, Ventana ventana,
            TipoEnemigo tipoEnemigo, Nave nave)
        {
            Posicion = posicion;
            Color = color;
            VentanaC = ventana;
            TipoEnemigoE = tipoEnemigo;
            Vivo = true;
            Vida = 100;
            _direccion = Direccion.Derecha;
            _tiempoDireccion = DateTime.Now;
            _tiempoDireccionAleatorio = 1000;
            _tiempoMovimiento = DateTime.Now;
            _tiempoDisparo = DateTime.Now;
            _tiempoDisparoAleatorio = 200;
            PosicionesEnemigo = new List<Point>();
            Balas = new List<Bala>();
            NaveC = nave;
        }
        public void Dibujar()
        {
            switch (TipoEnemigoE)
            {
                case TipoEnemigo.Normal:
                    DibujoNormal();
                    break;
                case TipoEnemigo.Boss:
                    DibujoBoss();
                    break;
                case TipoEnemigo.Menu:
                    DibujoNormal();
                    break;
            }
        }
        public void DibujoNormal()
        {
            Console.ForegroundColor = Color;
            int x = Posicion.X;
            int y = Posicion.Y;

            Console.SetCursorPosition(x + 1, y);
            Console.Write("--");
            Console.SetCursorPosition(x, y + 1);
            Console.Write("(00)");
            Console.SetCursorPosition(x, y + 2);
            Console.Write("I  I");

            PosicionesEnemigo.Clear();

            PosicionesEnemigo.Add(new Point(x + 1, y));
            PosicionesEnemigo.Add(new Point(x + 2, y));
            PosicionesEnemigo.Add(new Point(x, y + 1));
            PosicionesEnemigo.Add(new Point(x + 1, y + 1));
            PosicionesEnemigo.Add(new Point(x + 2, y + 1));
            PosicionesEnemigo.Add(new Point(x + 3, y + 1));
            PosicionesEnemigo.Add(new Point(x, y + 2));
            PosicionesEnemigo.Add(new Point(x + 3, y + 2));
        }
        public void DibujoBoss()
        {
            Console.ForegroundColor = Color;
            int x = Posicion.X;
            int y = Posicion.Y;

            Console.SetCursorPosition(x + 1, y);
            Console.Write("█▄▄▄▄█");
            Console.SetCursorPosition(x, y + 1);
            Console.Write("██ OO ██");
            Console.SetCursorPosition(x, y + 2);
            Console.Write("█▀▀▀▀▀▀█");

            PosicionesEnemigo.Clear();

            PosicionesEnemigo.Add(new Point(x + 1, y));
            PosicionesEnemigo.Add(new Point(x + 2, y));
            PosicionesEnemigo.Add(new Point(x + 3, y));
            PosicionesEnemigo.Add(new Point(x + 4, y));
            PosicionesEnemigo.Add(new Point(x + 5, y));
            PosicionesEnemigo.Add(new Point(x + 6, y));

            PosicionesEnemigo.Add(new Point(x, y + 1));
            PosicionesEnemigo.Add(new Point(x + 1, y + 1));
            PosicionesEnemigo.Add(new Point(x + 3, y + 1));
            PosicionesEnemigo.Add(new Point(x + 4, y + 1));
            PosicionesEnemigo.Add(new Point(x + 6, y + 1));
            PosicionesEnemigo.Add(new Point(x + 7, y + 1));

            PosicionesEnemigo.Add(new Point(x, y + 2));
            PosicionesEnemigo.Add(new Point(x + 1, y + 2));
            PosicionesEnemigo.Add(new Point(x + 2, y + 2));
            PosicionesEnemigo.Add(new Point(x + 3, y + 2));
            PosicionesEnemigo.Add(new Point(x + 4, y + 2));
            PosicionesEnemigo.Add(new Point(x + 5, y + 2));
            PosicionesEnemigo.Add(new Point(x + 6, y + 2));
            PosicionesEnemigo.Add(new Point(x + 7, y + 2));
        }
        public void Muerte()
        {
            if (TipoEnemigoE == TipoEnemigo.Normal)
            {
                MuerteNormal();
            }
            if (TipoEnemigoE == TipoEnemigo.Boss)
            {
                MuerteBoss();
            }
        }

        public void MuerteBoss()
        {
            Console.ForegroundColor = Color;
            foreach (Point item in PosicionesEnemigo)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write("▓");
                Thread.Sleep(200);
            }
            foreach (Point item in PosicionesEnemigo)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
                Thread.Sleep(200);
            }
            PosicionesEnemigo.Clear();
            foreach (Bala item in Balas)
            {
                item.borrar();
            }
            Balas.Clear();
        }
        public void MuerteNormal()
        {
            Console.ForegroundColor = ConsoleColor.White;
            int x = Posicion.X;
            int y = Posicion.Y;

            Console.SetCursorPosition(x + 1, y);
            Console.Write("xxZzz");
            Console.SetCursorPosition(x, y + 1);
            Console.Write("XXXX");
            Console.SetCursorPosition(x, y + 2);
            Console.Write("X  X");
            PosicionesEnemigo.Clear();

            foreach (Bala item in Balas)
            {
                item.borrar();
            }
            Balas.Clear();
        }
        public void borrar()
        {
            foreach (Point item in PosicionesEnemigo)
            {
                Console.SetCursorPosition(item.X, item.Y);
                Console.Write(" ");
            }
        }
        public void mover()
        {
            if (!Vivo)
            {
                Muerte();
                return;
            }

            int tiempo = 30;
            if (TipoEnemigoE == TipoEnemigo.Boss)
                tiempo = 20;
            if (DateTime.Now > _tiempoMovimiento.AddMilliseconds(tiempo))
            {
                borrar();
                DireccionAleatoria();
                Point posicionAux = Posicion;
                Movimiento(ref posicionAux);
                Colisiones(posicionAux);
                Dibujar();
                _tiempoMovimiento = DateTime.Now;
            }
            if (TipoEnemigoE != TipoEnemigo.Menu)
            {
                CrearBalas();
                Disparar();
            }
        }
        public void Colisiones(Point posicionAux)
        {
            int ancho = 3;
            if (TipoEnemigoE == TipoEnemigo.Boss)
                ancho = 7;

            int limiteInferior = VentanaC.LSup.Y + 15;
            if (TipoEnemigoE == TipoEnemigo.Menu)
                limiteInferior = VentanaC.LInf.Y - 1;

            if (posicionAux.X <= VentanaC.LSup.X)
            {
                _direccion = Direccion.Derecha;
                posicionAux.X = VentanaC.LSup.X + 1;
            }
            if (posicionAux.X + ancho >= VentanaC.LInf.X)
            {
                _direccion = Direccion.Izquierda;
                posicionAux.X = VentanaC.LInf.X - 1 - ancho;
            }
            if (posicionAux.Y <= VentanaC.LSup.Y)
            {
                _direccion = Direccion.Abajo;
                posicionAux.Y = VentanaC.LSup.Y + 1;
            }
            if (posicionAux.Y + 2 >= limiteInferior)
            {
                _direccion = Direccion.Arriba;
                posicionAux.Y = limiteInferior - 2;
            }

            Posicion = posicionAux;
        }
        public void Movimiento(ref Point posicionAux)
        {
            switch (_direccion)
            {
                case Direccion.Derecha:
                    posicionAux.X += 1;
                    break;
                case Direccion.Izquierda:
                    posicionAux.X -= 1;
                    break;
                case Direccion.Arriba:
                    posicionAux.Y -= 1;
                    break;
                case Direccion.Abajo:
                    posicionAux.Y += 1;
                    break;
            }
        }
        public void DireccionAleatoria()
        {
            if (DateTime.Now > _tiempoDireccion.AddMilliseconds(_tiempoDireccionAleatorio)
                && (_direccion == Direccion.Derecha || _direccion == Direccion.Izquierda))
            {
                Random random = new Random();
                int numAleatorio = random.Next(1, 5);
                switch (numAleatorio)
                {
                    case 1:
                        _direccion = Direccion.Derecha;
                        break;
                    case 2:
                        _direccion = Direccion.Izquierda;
                        break;
                    case 3:
                        _direccion = Direccion.Arriba;
                        break;
                    case 4:
                        _direccion = Direccion.Abajo;
                        break;
                }
                _tiempoDireccion = DateTime.Now;
                _tiempoDireccionAleatorio = random.Next(1000, 2000);
            }

            if (DateTime.Now > _tiempoDireccion.AddMilliseconds(50)
                && (_direccion == Direccion.Arriba || _direccion == Direccion.Abajo))
            {
                Random random = new Random();
                int numAleatorio = random.Next(1, 3);
                switch (numAleatorio)
                {
                    case 1:
                        _direccion = Direccion.Derecha;
                        break;
                    case 2:
                        _direccion = Direccion.Izquierda;
                        break;
                }
                _tiempoDireccion = DateTime.Now;
            }
        }
        public void CrearBalas()
        {
            if (DateTime.Now > _tiempoDisparo.AddMilliseconds(_tiempoDisparoAleatorio))
            {
                Random random = new Random();
                if (TipoEnemigoE == TipoEnemigo.Normal)
                {
                    Bala bala = new Bala(new Point(Posicion.X + 1, Posicion.Y + 2),
                        Color, TipoBala.Enemigo);
                    Balas.Add(bala);
                    _tiempoDisparoAleatorio = random.Next(200, 500);
                }
                if (TipoEnemigoE == TipoEnemigo.Boss)
                {
                    Bala bala = new Bala(new Point(Posicion.X + 4, Posicion.Y + 2),
                        Color, TipoBala.Enemigo);
                    Balas.Add(bala);
                    _tiempoDisparoAleatorio = random.Next(100, 150);
                }
                _tiempoDisparo = DateTime.Now;
            }

        }
        public void Disparar()
        {
            for (int i = 0; i < Balas.Count; i++)
            {
                if (Balas[i].mover(1, VentanaC.LInf.Y, NaveC))
                    Balas.Remove(Balas[i]);

            }
        }
        public void Informacion(int distanciaX)
        {
            Console.ForegroundColor = Color;
            Console.SetCursorPosition(VentanaC.LSup.X + distanciaX, VentanaC.LSup.Y - 1);
            Console.Write("Enemigo: " + (int)Vida + " %  ");
        }



    }
}