int[] arreglo = { 3, 7, 12, 18, 21, 38, 44 }; // Arreglo ordenado
int valor_Buscado = 21; // Valor a buscar
int izq = 0 ; // Inicio del arreglo
int der = arreglo.Length - 1; // Fin del arreglo
int mit = -1;
bool encontrado = false; // Variable para indicar si se encontró el valor

while(izq <= der){
    //Determinar la mitad
    int mit = (izq + der)/2; // Calcular el índice del elemento medio
    //Comparacion
    if (arreglo[mit] == valor_Buscado){
        encontrado = true;
        break;
    }else if (arreglo[mit] < valor_Buscado){
        izq = mit + 1;
    }else{
        der = mit - 1; // Buscar en la mitad izquierda
    }
}
if (encontrado == true){
    Console.WriteLine("El valor en indice" + mit);
}
else{
    Console.WriteLine("Valor no encontrado");
}
