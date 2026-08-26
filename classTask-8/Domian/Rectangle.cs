namespace Domian;

public class Rectangle: Shape
{
    public int C {get; set;}
    public Rectangle(int c)
    {
        C = c;
    }
    public override void CalculateArea(int A, int B)
    {
        System.Console.WriteLine($"Area of rectangle: {A * B}");
    }
    public override void CalculateVolume(int A, int B)
    {
        System.Console.WriteLine($"Volume of Rectangle: {A * B * C}");
    }

}
