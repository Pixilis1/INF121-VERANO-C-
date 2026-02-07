

using System;
using ProyRectangulo;

        //public static void Main(String[] args)
        //{
            Rectangulo a=new Rectangulo(3,5);
            Rectangulo b=new Rectangulo(5,2);
            Rectangulo c=new Rectangulo(6,3);
            a.mostrar();
            b.mostrar();
            c.mostrar();
        /*if (a.verificarMayor(b))
        {
            Console.WriteLine("es mayor")
        }
        else
        {
            Console.WriteLine("no es mayor");
        }*/

        //SUMAR 2 RECTANGULOS
        Rectangulo suma=new Rectangulo();
        suma=a+b;
        suma.mostrar();
        //}