// Progrma qwe permite calcular el IMC;
// Detectar las variables;
double peso = 0;
double altura = 0;
double imc = 0;
Console.WriteLine("ingrese su Peso (kg): ");
peso = double.Parse(Console.ReadLine());
Console.WriteLine("ingrese su altura:(m): ");
// calculamos
altura = double.Parse(Console.ReadLine());
//calcular el imc
imc = peso / Math.Pow(altura,2);
//Mostrar la informacion del usuario
Console.WriteLine( " su imc es: "+ imc);
