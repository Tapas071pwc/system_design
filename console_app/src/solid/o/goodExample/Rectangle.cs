namespace console_app.src.solid.o
{
    public class Rectangle : Shape
    {
        public double width{get; set;}
        public double height {get;set;}
        public override double CalculateArea()
        {
            return width*height;
        }
    }
}