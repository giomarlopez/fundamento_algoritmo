public class s07_arreglos
{
    public static void Main(string[] args)
    {
        int [] notas = new int [5];
        notas [0] = 15;
        notas [1] = 18;
        notas [2] = 12;
        notas [3] = 20;
        notas [4] = 11;

        Console.WriteLine("========= Reporte de Notas =========");
        Console.WriteLine("La nota es: ");
        imprimirArray(notas);
       
        int[] edades = new int [3];
        edades[0] = 18;
        edades[1] = 26;
        edades[2] = 30;
        Console.WriteLine("========= Reporte de Edades =========");
        Console.WriteLine("La edad es: ");
        imprimirArray(edades);
    }
    
    static void imprimirArray(int[] arreglo)
    {
    if ( arreglo.Length == 0)
    {
        Console.WriteLine(" no hay valores en el arreglo");
    }
    else{
        for (int i = 0; i < arreglo.Length; i++)
            {
              Console.WriteLine("Valor" + (i+1) + ": " + arreglo[i]);
            }
        }
    }
}
