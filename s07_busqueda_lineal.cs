int [] valores = [10, 20, 45, 12,68,90, 34, 56,
                78, 23, 89, 67, 45, 34,23, 12, 
                11, 99, 8, 7, 6, 5, 4, 3, 2, 1, 
                64, 77, 88, 49,54, 32, 21, 43, 
                65, 87, 98, 76, 54, 32,
                10, 11,];

//Mostrar el array al usuario
Console.WriteLine("valores almacenados: ");
for (int i = 0; i < valores.Length; i++){
    Console.Write(valores[i] + " , ");
}
//captura del valor a buscar
Console.WriteLine(" ingrese el valor a buscar: ");
int valorBuscar = int.Parse(Console.ReadLine());

//Busqueda lineal
int pos = -1;
for (int i = 0; i < valores.Length; i++){
    if (valores[i] == valorBuscar){
        pos = i;
        break;
    }
}
if (pos == -1){
    Console.WriteLine(" No hallado ");
}else{
    Console.WriteLine(" Valor encontrado en la posicion: " + pos);

}