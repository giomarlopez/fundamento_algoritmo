//declarar varianbbles
using System.Text;

double radio, resultado, bas_e, altura = 0;
// obtener los valores de entrada del usuario 
Console.WriteLine ( "ingrese el radio del circulo: ");
radio = double.Parse(Console.ReadLine());
// REALIZAR EL PROCESO (llamar a la funcion)
resultado = AreaCirculo(radio);
// mostrar el valor de lo procesado
Console.WriteLine(" el valor del area del circulo es: " + resultado);

// Calcular el area del triangulo
Console.WriteLine ( "ingrese la base de un triangulo: ");
bas_e = double.Parse(Console.ReadLine());
Console.WriteLine ( "ingrese la altura de un triangulo : ");
altura = double.Parse(Console.ReadLine());
// invocar llamar a la funcion
resultado = AreaTriangulo(bas_e, altura);
// mostrar el resultado al ususrio
Console.WriteLine(" el area del triangulo es: " + resultado);


// declarar la funcion areacirculo
// tipo de nombre_func( tipo dato para variable )
double AreaCirculo(double radio)
{
    // declarar variables
    double resultado = 0;
    // proceso
    resultado = Math.PI + Math.Pow(radio,2);
    // retorna el resultado
    return resultado; // no olvidar    
}

// declarar funcion del area del triangul
double AreaTriangulo(double bas_e, double altura)
{
// declarar variables
    double resultado = 0;
    // proceso 
    resultado = (bas_e * altura) /2;
    //retronar el valor
    return resultado;
}
