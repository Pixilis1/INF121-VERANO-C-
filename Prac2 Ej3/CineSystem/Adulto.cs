

public class Adulto : Cliente
{
    public Adulto(){}
    public Adulto(string nom,string c,int ed):base(nom,c,ed)
    {
        
    }
    public void leerAdulto()
    {
        base.leerCliente();
    }
    public void mostrarNiño()
    {
        base.mostrar();
    }

}