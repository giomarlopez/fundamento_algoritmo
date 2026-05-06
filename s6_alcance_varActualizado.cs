
int cont = 100; // variable main
cont ++;
Contar();
Contar();
Contar();
Console.WriteLine("var Main: " + cont);

void Contar()
{
    int cont = 0;
    cont++; //suma 1 a la variable local cont
    Console.WriteLine("var funcion:  " + cont);
}