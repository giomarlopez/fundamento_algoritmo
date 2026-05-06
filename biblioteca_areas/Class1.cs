namespace biblioteca_areas;

public class Class1
{
    public double areacuadrado(double lado)
    {
        return lado * lado;
    }
    public double areatriangulo(double _base, double altura)
    {
        return (_base * altura) / 2;
    }
    public double areacirculo(double radio)
    {
        return Math.PI * radio * radio;
    }

}
