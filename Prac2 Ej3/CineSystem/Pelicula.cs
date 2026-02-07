

public class Pelicula
{
    private string nombre,genero;
    private double duracion;
    public Pelicula()
    {
        this.nombre="";
        this.genero="";
        this.duracion=0;
    }
    public Pelicula(string nom,string gen,double dur)
    {
        this.nombre=nom;
        this.genero=gen;
        this.duracion=dur;
    }
    public void leerPelicula()
    {
        Console.WriteLine("Nombre de la pelicula:");
        this.nombre=Console.ReadLine();
        Console.WriteLine("Genero de la pelicula:");
        this.genero=Console.ReadLine();
        Console.WriteLine("Nombre de la pelicula:");
        this.duracion=double.Parse(Console.ReadLine());
    }
    public void mostrarPelicula()
    {
        Console.WriteLine("DATOS DE LA PELICULA");
        Console.WriteLine("Nombre:"+this.nombre+"| Genero:"+this.genero+"| Duracion:"+this.duracion);
    }
    public string Nombre
    {
        get {return this.nombre;}
        set {this.nombre=value;}
    }
    public string Genero
    {
        get {return this.genero;}
        set {this.genero=value;}
    }
    public double Duracion
    {
        get {return this.duracion;}
        set {this.duracion=value;}
    }
}