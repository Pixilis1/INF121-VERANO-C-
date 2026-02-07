

public class Cine
{
    private string nombre,ubicacion,duenio;
    private Pelicula[] pelis;
    private int cantPelis;
    public Cine()
    {
        this.nombre="";
        this.ubicacion="";
        this.duenio="";
        this.pelis=new Pelicula[9];
        this.cantPelis=0;
    }
    public Cine(string nom,string ubi,string due,int maxPelis)
    {
        this.nombre=nom;
        this.ubicacion=ubi;
        this.duenio=due;
        this.pelis=new Pelicula[maxPelis];
        this.cantPelis=0;
    }
    public void agregarPelicula(Pelicula p)
    {
        if (cantPelis < pelis.Length)
        {
            pelis[cantPelis]=p;
            cantPelis++;
            Console.WriteLine("Película agregada correctamente.");
        }
        else
            {
                Console.WriteLine("Error: No hay espacio para más películas.");
            }
    }
    public void leer()
    {
        Console.WriteLine("INGRESANDO DATOS DEL CINE");
        Console.WriteLine("Nombre:");
        this.nombre=Console.ReadLine();
        Console.WriteLine("Ubicacion:");
        this.ubicacion=Console.ReadLine();
        Console.WriteLine("Duenio:");
        this.duenio=Console.ReadLine();
        Console.WriteLine("Cuantas peliculas desea agregar?:");
        int numPelis=int.Parse(Console.ReadLine());
        for(int i = 0; i < numPelis; i++)
        {
            Console.WriteLine("Ingrese las peliculas");
            Pelicula peli=new Pelicula();
            peli.leerPelicula();
            agregarPelicula(peli);
        }
    }
}