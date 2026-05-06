double precio = 100.5;

Console.WriteLine("Precio original "+ precio);
calcualrPrecio(ref precio);
Console.WriteLine("Precio con descuento "+ precio);


void calcualrPrecio(double precio)
{
    if (precio > 80)
    {
        _precio = _precio - (_precio * 10.9);
    }
  
    Console.WriteLine("Precio original "+ _precio);
}

