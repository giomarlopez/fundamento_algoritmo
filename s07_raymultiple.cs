int indice = 0;
int maximONumeroRgistro = 5;
String nombresCompletos;
String grado;
double promedioFinal;
int numeroRegistros = 0;

String[] registroNombres = new String[maximONumeroRgistro];
String[] registroGrados = new String[maximONumeroRgistro];
double[] registroPromedios = new double[maximONumeroRgistro];

Console.WriteLine("ingrese el numero de registros de alumnos");
numeroRegistros = int.Parse(Console.ReadLine());
while (numeroRegistros > indice)
{
    Console.WriteLine("Resgistro nota" + (indice + 1));


    //captra de los datos del usuario
    Console.WriteLine("Ingrese el nombre completo: ");
    nombresCompletos = Console.ReadLine();
    Console.WriteLine("Ingrese el grado: ");
    grado = Console.ReadLine();
    Console.WriteLine("Ingrese el promedio del alumno: ");
    promedioFinal = double.Parse(Console.ReadLine());

    //Insertar infomracion en registro
    registroNombres[indice] = nombresCompletos;
    registroGrados[indice] = grado;
    registroPromedios[indice] = promedioFinal;

    Console.WriteLine("informacion registrada exitosamente");

    indice++;
}
for (int i = 0; i < numeroRegistros; i++)
{
    Console.WriteLine("Registro " + (i + 1));
    Console.WriteLine("Nombre: " + registroNombres[i] + "        Grado: " + registroGrados[i] + "      Nota: " + registroPromedios[i]   );
    Console.WriteLine();
}


