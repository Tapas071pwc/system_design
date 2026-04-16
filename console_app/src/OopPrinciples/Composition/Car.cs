public class Car3
{
    private readonly Engine engine = new Engine();
    private readonly Chasis chasis = new Chasis();
    private readonly Seats seats = new Seats();
    public void StartCar()
        {
            engine.Start();
            chasis.Support();
            seats.Sit();
            Console.WriteLine("Car started");
        }
}