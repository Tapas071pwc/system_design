using console_app.src.solid.i;

namespace console_app.src.solid.d
{
    
    public class Car
    {
       private IEngine engine ;
        public Car( IEngine engine) {
           this.engine= engine;
        }
    }

}