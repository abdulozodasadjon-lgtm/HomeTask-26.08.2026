using System.Runtime.ConstrainedExecution;

namespace Domian;

public class Sphere: Shape
{
    public override void CalculateArea(int a, int b)
    {
        System.Console.WriteLine($"Area of Sphere: {4 * Math.PI * Math.Pow(a, 2)}");
    }

    public override void CalculateVolume(int r, int b)
    {
        System.Console.WriteLine($"Volume of Sphere: {(4.0 / 3.0) * Math.PI * Math.Pow(r, 3)}");
    }
}
