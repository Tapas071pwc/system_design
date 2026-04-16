// Abstraction 

public class EmailService
{
      // bad example
      /* 
    public void Connect()
    {
        Console.WriteLine("Connecting to the Email Service.. ");
    }
  
    public void SendEmail()
    {
        Console.WriteLine("Sending the Email... ");
    }

 
    public void Authenticate()
    {
        Console.WriteLine("Authenticating the user.. ");
    }
    public void Disconnecting()
    {
        Console.WriteLine("Disconnecting with the email server.. ");
    }
    */

    // Good example

     private void Connect()
    {
        Console.WriteLine("Connecting to the Email Service.. ");
    }
  
    public void SendEmail()
    {
        Connect();
        Authenticate();
        Console.WriteLine("Sending the Email... ");
        Disconnecting();

    }

 
    private void Authenticate()
    {
        Console.WriteLine("Authenticating the user.. ");
    }
    private void Disconnecting()
    {
        Console.WriteLine("Disconnecting with the email server.. ");
    }

}