using System;
using Project.UserAccount;

namespace Project.Run
{
    public class CarShop
    {
        public void ShowCars()
        {
            Console.WriteLine("--- Available Cars ---");
            foreach (var car in CarManager.cars)
            {
                if (!car.IsSold)
                {
                    Console.WriteLine($"ID: {car.Id}");
                    Console.WriteLine($"Name: {car.Name}");
                    Console.WriteLine($"Model: {car.Model}");
                    Console.WriteLine($"Price: {car.Price:C}");
                    Console.WriteLine($"License Plate: {car.Number}");
                    Console.WriteLine("-----------------------");
                }
            }
        }
    }
}
