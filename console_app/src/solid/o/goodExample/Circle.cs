namespace console_app.src.solid.o
{
    public class Circle : Shape
    {
        public int Radius{get;set;}
        public override double CalculateArea()
        {
            return Math.PI* Math.Pow(Radius,2);
        }
    }    
}