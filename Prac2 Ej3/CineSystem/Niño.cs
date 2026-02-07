

public class Niño:Cliente
{
    public Niño():base()
    {
        
    }
    public Niño(string nom,string c,int ed):base(nom,c,ed){}
    public void leerNiño()
    {
        base.leerCliente();
    }
    public void mostrarNiño()
    {
        base.mostrar();
    }
}