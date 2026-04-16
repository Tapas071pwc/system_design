public class Order
{

    private readonly INotificationService notificationService;
    
    public Order( INotificationService notificationService)
    {
        this.notificationService = notificationService;
    }
    public void PlaceOrder()
    {
        Console.WriteLine("Order created successfully... ");
        notificationService.SendNotification();
    }

}