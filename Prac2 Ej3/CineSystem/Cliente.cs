

public class Cliente
{
    protected string nombre,ci;
    protected int edad;
    public Cliente()
    {
        this.nombre="";
        this.ci="";
        this.edad=0;
    }
    public Cliente(string nom,string ci,int ed)
    {
        this.nombre=nom;
        this.ci=ci;
        this.edad=ed;
    }
    public void leerCliente()
    {
        Console.WriteLine("Ingrese nobre del Cliente:");
        this.nombre=Console.ReadLine();
        Console.WriteLine("Ingrese CI del Cliente:");
        this.ci=Console.ReadLine();
        Console.WriteLine("Ingrese edad del Cliente:");
        this.edad=int.Parse(Console.ReadLine());
    }
    public void mostrar()
    {
        Console.WriteLine("| Nombre"+this.nombre+ "| CI:"+this.ci+"| Edad:"+this.edad +" |");
    }
    public string Nombre
    {
        get {return this.nombre;}
        set {this.nombre=value;}
    }
    public string Ci
    {
        get {return this.ci;}
        set {this.ci=value;}
    }
    public int Edad
    {
        get {return this.edad;}
        set {this.edad=value;}
    }
}