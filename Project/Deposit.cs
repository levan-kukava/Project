using Project.UserAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Deposit
    {
        public static void AddBalance(UserInfo user)
        {
            Console.WriteLine("--- Add Funds to Account ---");
            Console.WriteLine($"Current Balance for {user.UserName}: {user.Balance:C}");

            Console.Write("Enter the amount to add: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amountToAdd) || amountToAdd <= 0)
            {
                Console.WriteLine("Invalid amount. Please enter a positive number.");
                return;
            }

            Console.WriteLine("\n--- Enter Payment Information ---");

            Console.Write("Enter Card Number (12 digits): ");
            string cardNumber = Console.ReadLine();
            if (cardNumber.Length != 12)
            {
                Console.WriteLine("Invalid card number. Must be exactly 12 digits.");
                return; 
            }

            Console.Write("Enter Expiration Date (MM/YY, 4 digits): ");
            string expiryDate = Console.ReadLine();
            if (expiryDate.Length != 4)
            {
                Console.WriteLine("Invalid expiration date. Must be exactly 4 digits.");
                return; 
            }

            Console.Write("Enter CVC (3 digits): ");
            string cvc = Console.ReadLine();
            if (cvc.Length != 3)
            {
                Console.WriteLine("Invalid CVC. Must be exactly 3 digits.");
                return; 
            }

            
            Console.WriteLine("\nProcessing payment...");

            
            user.Balance += amountToAdd;

            Console.WriteLine("Payment successful!");
            Console.WriteLine($"\nSuccessfully added {amountToAdd:C} to your account. Your new balance is {user.Balance:C}.");
            Console.WriteLine($"Welcome back, {user.UserName}!");
        }
    }
}