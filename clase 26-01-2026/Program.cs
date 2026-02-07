// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Fraccion<int> a=new Fraccion<int>(3,5);
a.mostrar();

Fraccion<char> b=new Fraccion<char>('c','d');
b.mostrar();

Fraccion<string> c=new Fraccion<string>("uno","dos");
c.mostrar();

Fraccion<int> d=new Fraccion<int>();
int x=5,y=8;
d.leer(x,y);
d.mostrar();
if(a.igual(d)) //no se puede comparar un char con un int, siempre tienen que ser del mismo tipo de dato
{
    Console.WriteLine("iguales");
}
else
{
    Console.WriteLine("distintos");
}

Fraccion<int> e=new Fraccion<int>(3,0);
e.mostrar();
e.divicion(5,0);
