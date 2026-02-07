using System;
using Project.CarSellShop;
using Project.UserAccount;

namespace Project.Run
{
    public class Menu
    {
        public static void Run(UserInfo loggedInUser)
        {
            bool loggedOut = false;

            while (!loggedOut)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine($"Welcome back, {loggedInUser.UserName}!");
                Console.WriteLine($"Your Balance is {loggedInUser.Balance:C}");
                Console.WriteLine("1) Buy Car");
                Console.WriteLine("2) Sell Car");
                Console.WriteLine("3) Show all cars");
                Console.WriteLine("4) Show cars i bought");
                Console.WriteLine("5) Car Quiz");
                Console.WriteLine("6) Fill Balance");
                Console.WriteLine("7) Play Car Game ");
                Console.WriteLine("8) Log Out");
                Console.WriteLine("Select an option:");

                switch (Console.ReadLine())
                {
                    case "1":

                        BuyCar ShowCar = new BuyCar();
                        ShowCar.ShowAvailableCars();

                        Console.Write("Enter car brand: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter car model: ");
                        string model = Console.ReadLine();

                        Console.Write("Enter license plate number: ");
                        string number = Console.ReadLine();

                        BuyCar buyCar = new BuyCar();
                        buyCar.BuyCarFromShop(name, model, number, loggedInUser);
                        break;


                    case "2":
                        Console.Write("Enter license plate number of the car to sell: ");
                        string plate = Console.ReadLine();
                        SellCar sellCar = new SellCar();
                        sellCar.SellCarToShop(plate, loggedInUser);
                        break;

                    case "3":
                        CarShop shop = new CarShop();
                        shop.ShowCars();
                        break;

                    case "4":
                        BoughtCars.PrintBoughtCars();
                        break;

                    case "5":
                        Quiz.StartQuiz();
                        break;
                        
                    case "6":
                        Deposit.AddBalance(loggedInUser);
                        break;
                    case "7": 
                        CarGame.StartGame(); 
                        break;
                    case "8":
                        Console.WriteLine("Logging out.");
                        loggedOut = true;
                        break;
                    default:
                        Console.WriteLine("Please Select a valid number.");
                        break;

                }
            }
        }
    }
}
