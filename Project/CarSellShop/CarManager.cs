using System;
using System.Collections.Generic;

namespace Project.Run
{
    public static class CarManager
    {
        public static List<Car> cars = new List<Car>
        {
            new Car(1, "Toyota", "Corolla", "ABC-123", "CarShop", 15000),
            new Car(2, "Honda", "Civic", "DEF-456", "CarShop", 18000),
            new Car(3, "Ford", "Focus", "GHI-789", "CarShop", 12000),
            new Car(4, "Nissan", "Sentra", "JKL-101", "CarShop", 14500),
            new Car(5, "Chevrolet", "Malibu", "MNO-202", "CarShop", 21000),
            new Car(6, "Hyundai", "Elantra", "PQR-303", "CarShop", 17500),
            new Car(7, "Kia", "Forte", "STU-404", "CarShop", 16000),
            new Car(8, "Volkswagen", "Jetta", "VWX-505", "CarShop", 23000),
            new Car(9, "Subaru", "Impreza", "YZA-606", "CarShop", 22500),
            new Car(10, "Mazda", "3", "BCD-707", "CarShop", 19500),
            new Car(11, "Mercedes", "C-Class", "EFG-808", "CarShop", 45000),
            new Car(12, "BMW", "3 Series", "HIJ-909", "CarShop", 48000),
            new Car(13, "Audi", "A4", "KLM-111", "CarShop", 46500)
        };

        public static void PrintAllCars()
        {
            Console.WriteLine("--- Car Information ---");
            foreach (var car in cars)
            {
                Console.WriteLine($"ID: {car.Id}");
                Console.WriteLine($"Name: {car.Name}");
                Console.WriteLine($"Model: {car.Model}");
                Console.WriteLine($"Number: {car.Number}");
                Console.WriteLine($"Price: {car.Price:C}");
                Console.WriteLine($"Buyer Name: {car.BuyerName}");
                Console.WriteLine($"Is Sold: {car.IsSold}");
                Console.WriteLine("-----------------------");
            }
        }
    }
}
