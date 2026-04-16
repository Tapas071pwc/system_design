namespace console_app.src.solid.i
{
    
    public class Circle : Ishape2D
    {
        public double Radius{set;get;}
        public double Area()
        {
            
            return Math.PI * (Math.Pow(Radius,2));
        }
        
    }

}