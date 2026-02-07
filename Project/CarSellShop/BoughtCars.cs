using System;
using System.Collections.Generic;

namespace Project.CarSellShop
{
    public static class BoughtCars
    {
        public static List<Car> boughtCars = new List<Car>();

        public static void PrintBoughtCars()
        {
            Console.WriteLine("--- Your Cars ---");
            if (boughtCars.Count == 0)
            {
                Console.WriteLine("You have not bought any cars yet.");
                return;
            }
            foreach (var car in boughtCars)
            {
                Console.WriteLine($"ID: {car.Id}");
                Console.WriteLine($"Name: {car.Name}");
                Console.WriteLine($"Model: {car.Model}");
                Console.WriteLine($"Number: {car.Number}");
                Console.WriteLine($"Price: {car.Price:C}");
                Console.WriteLine($"Buyer Name: {car.BuyerName}");
                Console.WriteLine("-----------------------");
            }
        }
    }
}