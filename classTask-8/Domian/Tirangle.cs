namespace Domian;

public class Tirangle: Shape
{
    public int C;
    public override void CalculateArea(int A, int B)
    {
        System.Console.WriteLine($"Area of Tirangle: {A * B / 2}");
    }
    public override void CalculateVolume(int A, int B)
    {
        System.Console.WriteLine($"{Math.Sqrt(((A + B + C) / 2) * (((A + B + C) / 2) - A) * (((A + B + C) / 2) - B) * (((A + B + C) / 2) - C))}");
    }
    
}
