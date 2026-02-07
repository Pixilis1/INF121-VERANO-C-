

int n=5;
int[] a=new int[];
try
{
    for(int k=0;k<n;k++)
    {
        a[k]=int.Parse(Console.ReadLine());
    }
}
catch(Exception e)
{
    Console.WriteLine("hubo un problema"+e.ToString());
}
finally
{
    Console.WriteLine("Esto se ejecuta si o si");
}

for (int k=0;k<n;k++)
{
    
}