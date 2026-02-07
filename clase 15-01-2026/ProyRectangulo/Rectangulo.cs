

using System;
namespace ProyRectangulo
{
    public class Rectangulo
    {
        //ATRIBUTOS
        private double bas;
        private double altura;
        private double area;
        private double perimetro;
        //METODOS
        public Rectangulo()
        {
            this.bas=0;
            this.altura=0;
            this.area=0;
            this.perimetro=0;
        }
        public Rectangulo(double b, double a)
        {
            this.bas=b;
            this.altura=a;
            this.area=this.bas*this.altura;
            this.perimetro=2*(this.bas)+2*(this.altura);
        }
        public void leer()
        {
            Console.WriteLine("---INGRESANDO DATOS DEL RECTANGULO---");
            Console.WriteLine("Base:");
            this.bas=double.Parse(Console.ReadLine());
            Console.WriteLine("Altura:");
            this.altura=double.Parse(Console.ReadLine());
            this.area=this.bas*this.altura;
            this.perimetro=2*(this.bas)+2*(this.altura);
        }
        public void mostrar()
        {
            Console.WriteLine("----Mostrando datos----");
            Console.WriteLine("BASE: "+this.bas);
            Console.WriteLine("ALTURA: "+this.altura);
            Console.WriteLine("AREA: "+this.area);
            Console.WriteLine("PERIMETRO: "+this.perimetro);
            Console.WriteLine("--------------------------------");
        }
        public double getBas(){return this.bas;}
        public double getAltura(){return this.altura;}
        public double getArea(){return this.area;}
        public double getPerimetro(){return this.perimetro;}

        public void setBas(double b){this.bas=b;}
        public void setAltura(double a){this.altura=a;}
        public void setArea(double area){this.area=area;}
        public void setPerimetro(double p){this.perimetro=p;}

        public bool verificarMayor(Rectangulo rec2)
        {
            if (this.area > rec2.area)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool verificarMayor(Rectangulo rec2, Rectangulo rec3)
        {
            if(this.area>rec2.area && this.area > rec3.area)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static Rectangulo operator + (Rectangulo rec1, Rectangulo rec2)
        {
            Rectangulo suma=new Rectangulo();
            suma.bas=rec1.bas+rec2.bas;
            suma.altura=rec1.altura+rec2.altura;
            suma.area=suma.bas*suma.altura;
            suma.perimetro=2*suma.bas+2*suma.altura;
            return suma;
        }
        public static Rectangulo operator * (Rectangulo rec1, Rectangulo rec2)
        {
            Rectangulo prod=new Rectangulo();
            prod.bas=rec1.bas*rec2.bas;
            prod.altura=rec1.altura*rec2.altura;
            prod.area=rec1.area*rec2.area;
            prod.perimetro=rec1.perimetro*rec2.perimetro;
            return prod;
        }
        public static bool operator == (Rectangulo rec1, Rectangulo rec2)
        {
            bool resultado;
            if(rec1.bas==rec2.bas && rec1.altura == rec2.altura)
            {
                resultado=true;
            }
            else
            {
                resultado=false;
            }
            return resultado;
        }
        public static bool operator !=(Rectangulo rec1, Rectangulo rec2)
        {
            if(rec1.bas!=rec2.bas || rec1.altura != rec2.altura)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        //aumento de chatgpt
        /*public static bool operator !=(Rectangulo rec1, Rectangulo rec2)
        {
            return !(rec1 == rec2);
        }*/

        public override bool Equals(object obj)
{
    if (obj is Rectangulo r)
        return bas == r.bas && altura == r.altura;
    return false;
}

public override int GetHashCode()
{
    return bas.GetHashCode() ^ altura.GetHashCode();
}
    }
}