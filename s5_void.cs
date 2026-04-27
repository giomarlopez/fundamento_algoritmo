//declara la variable de tipo void
string nombrecompleto ="";
// SOLICITAR AL USUARIO SU NOMBRE COMPLETO
Console.WriteLine("Ingrese su nombre completo: ");
nombrecompleto = Console.ReadLine();
// Mostrar el nombre completo del usuario
saludar(nombrecompleto);

void saludar(string nombres)
{
    Console.WriteLine(" Hola " + nombrecompleto + ", Bienvenido a mi Sistema");
}