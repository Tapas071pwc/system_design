public class UserService
{
    public void Register( User user)
    {
        // Register user logic...

        // send email 
        EmailSender2 emailSender = new EmailSender2(); // multiple responsibility of the class
        emailSender.SendEmail("hello how are you");
    }     

}