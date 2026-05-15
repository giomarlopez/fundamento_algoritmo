//Declaracion
//Recordar arrays son de tamaño definido 

int[]nums= new int[5]; //arreglo de 5 elementos 
string[] nom = new string[5]; 

Console.WriteLine(nums[4]); // sale 0
Console.WriteLine(nom[4] == null); // sale null

int[] nums2 = {3,2,4,1,5};
string[] nombres = new string []{"Juan", "Maria", "Pedro", "Ana"};

//Agregar  un valor
nums[1] = 100;
//Acceder a un 
Console.WriteLine(nums[1]); 
//modificar un valor
nums[1] = 50;    
Console.WriteLine(nums[1]); 


Console.WriteLine( "Mostrar los datos de un array");
//mostrar un array
for (int i = 0;i < nums2.Length; i++)
{
    Console.WriteLine(nums2[i]);
}
//Encontrar si el valor 1 esta en el array nums2|
int valor_a_Buscar = 200;
bool encontrado = false;
//recorer el array
for (int i = 0;i < nums2.Length; i++)
    {
        if(nums2[i] == valor_a_Buscar)
        {
            Console.WriteLine(" Valor encontado ");
            encontrado = true;
            break;
        }
    }
    if(encontrado == false)
    {
        Console.WriteLine("Valor no encontrado");
    }
// ordenamiento



