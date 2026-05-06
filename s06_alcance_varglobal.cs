public class s6_alcance_varglobal
{
    public static int cont = 0;
    public static void Main(String[] args)
   
    {
        Console.WriteLine(" calor de cont: " + cont);
        Contar();
        Contar();
        Contar();
        Console.WriteLine(" valor de cont: " + cont);
    }

    public static void Contar()
    {
        cont++;
        Console.WriteLine(" valor de cont: " + cont);
    }
}

