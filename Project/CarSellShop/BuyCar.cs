using System;
using Project.UserAccount;
using Project.CarSellShop;
using System.IO;

namespace Project.Run
{
    public class BuyCar
    {
        public void BuyCarFromShop(string name, string model, string number, UserInfo user)
        {
            Console.WriteLine("\n--- Buying a Car ---");
            Car carToBuy = CarManager.cars.Find(c =>
                c.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                c.Model.Equals(model, StringComparison.OrdinalIgnoreCase) &&
                c.Number.Equals(number, StringComparison.OrdinalIgnoreCase));

            if (carToBuy == null)
            {
                Console.WriteLine("Error: The specified car is not in our inventory.");
                return;
            }
            if (carToBuy.IsSold)
            {
                Console.WriteLine("Error: This car is not for sale.");
                return;
            }
            if (user.Balance < carToBuy.Price)
            {
                Console.WriteLine("Error: Not enough balance to buy this car.");
                return;
            }

            user.Balance -= carToBuy.Price;
            carToBuy.BuyerName = user.UserName;
            carToBuy.IsSold = true;

            CarManager.cars.Remove(carToBuy);
            BoughtCars.boughtCars.Add(carToBuy);
            
            SaveBoughtCarToFile(carToBuy, user.UserName);

            Console.WriteLine($"Success! You have bought the {carToBuy.Name} {carToBuy.Model}. Your new balance is {user.Balance:C}.");
        }

        public void ShowAvailableCars()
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

        private void SaveBoughtCarToFile(Car car, string buyerName)
        {
            string projectRootPath = AppDomain.CurrentDomain.BaseDirectory;
            while (!Directory.Exists(Path.Combine(projectRootPath, "CarDocs")))
            {
                projectRootPath = Directory.GetParent(projectRootPath).FullName;
                if (projectRootPath == null || projectRootPath.Length < 3)
                {
                    Console.WriteLine("Could not find the CarDocs folder. Check your project structure.");
                    return;
                }
            }

            string directoryPath = Path.Combine(projectRootPath, "CarDocs");
            string fileName = "bought_cars.json";
            string filePath = Path.Combine(directoryPath, fileName);

            try
            {
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine($"Car: {car.Name} {car.Model}");
                    writer.WriteLine($"License Plate: {car.Number}");
                    writer.WriteLine($"Price: {car.Price:C}");
                    writer.WriteLine($"Buyer: {buyerName}");
                    writer.WriteLine("-----------------------");
                    writer.WriteLine();
                }

                Console.WriteLine($"Car details saved to '{filePath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while saving the car to file: {ex.Message}");
            }
        }



    }
}