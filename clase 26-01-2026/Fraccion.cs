
public class Fraccion<TD>
{
    private TD num;
    private TD den;
    public Fraccion()
    {
        
    }
    public Fraccion(TD num, TD den)
    {
        this.num=num;
        this.den=den;
    }
    public void leer(TD a,TD b)
    {
        this.num=a;
        this.den=b;
    }
    public void mostrar()
    {
        Console.WriteLine(this.num+"/"+this.den);
    }
    public TD getNum(){return this.num;}
    public TD getDen(){return this.den;}
    public void setNum(TD n){this.num=n;}
    public void setDen(TD d){this.den=d;}
    public bool igual(Fraccion<TD> x)
    {
        if(this.num.Equals(x.num) && this.den.Equals(x.den))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public double divicion(int a,int b)
    {
        try
        {
            return (double)a / b;
        }
        catch(DivideByZeroException exc)
        {
                Console.WriteLine("ERROR NO SE PUEDE..."+exc.ToString());
                return 0;
        }
    }
}

