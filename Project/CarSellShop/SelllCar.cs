using System;
using Project.UserAccount;
using Project.CarSellShop;
using Project.Run;

namespace Project.Run
{
    public class SellCar
    {
        public void SellCarToShop(string plate, UserInfo user)
        {
            Console.WriteLine("\n--- Selling a Car ---");

            Car carToSell = BoughtCars.boughtCars.Find(c =>
                c.Number.Equals(plate, StringComparison.OrdinalIgnoreCase) &&
                c.BuyerName.Equals(user.UserName, StringComparison.OrdinalIgnoreCase));

            if (carToSell == null)
            {
                Console.WriteLine("Error: You do not own a car with that license plate.");
                return;
            }

            Random random = new Random();
            decimal sellingPrice = (decimal)carToSell.Price * (decimal)(random.NextDouble() * 0.4 + 0.6);

            user.Balance += (int)sellingPrice;
            carToSell.BuyerName = "CarShop";
            carToSell.IsSold = false;

            BoughtCars.boughtCars.Remove(carToSell);
            CarManager.cars.Add(carToSell);

            Console.WriteLine($"Success! You have sold your {carToSell.Name} {carToSell.Model} for {sellingPrice:C}. Your new balance is {user.Balance:C}.");
        }
    }
}