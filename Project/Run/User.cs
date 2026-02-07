using Project.UserAccount;
using System;

namespace Project.Run
{
    public class User
    {
        public static void Run()
        {
            bool loggedIn = false;

            while (!loggedIn)
            {
                Console.WriteLine("\nGB Auto Shop");
                Console.WriteLine("1) Log In");
                Console.WriteLine("2) Register");
                Console.WriteLine("3) See all Users");
                Console.WriteLine("4) Exit");
                Console.WriteLine("Select an option:");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        UserInfo loggedInUser = Login.Authenticate();
                        if (loggedInUser != null)
                        {
                            Console.WriteLine($"Welcome back, {loggedInUser.UserName}!");
                            Console.WriteLine($"Your Balance is {loggedInUser.Balance:C}");
                            Menu.Run(loggedInUser);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Login failed. Please try again.");
                        }
                        break;

                    case "2":
                        Register.Signup();
                        break;
                    case "3":
                        UserManager.PrintAllUsers();
                        break;
                    case "4":
                        Console.WriteLine("Exiting GB Auto Shop. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Please enter 1, 2, or 3.");
                        break;
                }
            }
        }
    }
}
