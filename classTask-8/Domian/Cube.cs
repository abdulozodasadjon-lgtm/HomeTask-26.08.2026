namespace Domian;

public class Cube: Shape
{
    public int C;
    public override void CalculateArea(int A, int B)
    {
        System.Console.WriteLine($"Area of Cube: {A * B}");
    }
    public override void CalculateVolume(int A, int B)
    {
        System.Console.WriteLine($"Volume of Cube: {A * B * C}");
    }
}
