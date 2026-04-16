namespace console_app.src.solid.i
{
    
    public class Sphere : IShape3D
    {
        public double Radius{get; set;}
        public double Volume()
        {
            return (4.0/3.0)*Math.PI*(Math.Pow(Radius,3));
        }
        public double Area()
        {
            return 4* (Math.PI) *(Math.Pow(Radius,2));
        }
    }

}