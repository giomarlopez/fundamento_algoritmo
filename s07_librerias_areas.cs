public class  s7_librerias_areas
{
    public double AreaCuadrado(double lado)
    {
    return lado * lado;
    }
    public double AreaRectangulo(double baseRectangulo, double altura)
    {    return baseRectangulo * altura;
    }
    public double AreaTriangulo(double baseTriangulo, double altura)
    {    return (baseTriangulo * altura) / 2;
    }
    public double AreaCirculo(double radio)
    {    return Math.PI * Math.Pow(radio, 2);
    }
}