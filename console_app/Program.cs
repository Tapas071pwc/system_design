// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// -----------------------example of the Encapsulation -----------------------------

/*
// var a = new BankAccount();
// a.greet();
// BankAccount.greet();
var abcBank = new BankAccount(100, "abc");
// abcBank.Greet();
abcBank.Deposit(Convert.ToDecimal(105.0));
abcBank.Withdraw(Convert.ToDecimal(50.0));
decimal balance = abcBank.GetBalance();
Console.WriteLine("total balance that you have "+ balance);
*/


// -----------------------example of the Abstraction -----------------------------
/* 
// bad example
// EmailService email_service = new EmailService();
// email_service.Connect();
// email_service.Authenticate();
// email_service.SendEmail();
// email_service.Disconnecting();

// good example

EmailService emailService = new EmailService();
emailService.SendEmail(); // abstracting out all the hidden layer

*/

// -----------------------example of the Inheritance -----------------------------

/* 
Car car = new Car();
car.Brand = "Tata";
car.numberOfDoors = 4;
car.numberOfWheel = 4;

Bike bike = new Bike();
bike.Brand= "TVS";
bike.numberOfWheel =2;
bike.Start();
*/

// -----------------------example of the Polymorphism -----------------------------
/* 

List<Vehicle2>  vehicles = new List<Vehicle2>();
vehicles.Add( new Car2 {Brand ="Toyota", Model = "something"});
vehicles.Add( new Bike2 {Brand ="TVS", Model = "Apache"});
foreach(var vehicle in vehicles)
{
    vehicle.Start();
}

*/

// -----------------------example of the Coupling -----------------------------
/*

Order order  = new Order(new SmsSender());
order.PlaceOrder();

*/

// -----------------------example of the Coupling -----------------------------

/* 
Car3 car = new Car3();

car.StartCar();
*/

// -----------------------example of the dependency inversion principle -----------------------------





