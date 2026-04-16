using System.Collections;

public class Shape
{
    public ShapeType Type{get; set;}
    public double width {get; set;}
    public double height {get; set;}
    public double radius {get; set;}

    public double CalculateArea ()
    {
        switch(Type)
        {
            case ShapeType.Circle:
                return Math.PI * Math.Pow(radius, 2);
            case ShapeType.Rectangle:
                return width * height;
            default:
                throw new InvalidOperationException("type is not supported");
        }
    }
}