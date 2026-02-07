using System;
using System.Linq;
using Project.UserAccount;
using System.Collections.Generic;

namespace Project.UserAccount
{
    public class Login
    {
        public static UserInfo Authenticate()
        {
            Console.WriteLine("Enter UserName:");
            string usernameInput = Console.ReadLine();

            Console.WriteLine("Enter Password:");
            string passwordInput = Console.ReadLine();

            UserInfo existingUser = UserManager.users.FirstOrDefault(u => u.UserName.Equals(usernameInput, StringComparison.OrdinalIgnoreCase));

            if (existingUser != null && existingUser.Password == passwordInput)
            {
                Console.WriteLine("Logged in successfully!");
                return existingUser;
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
                return null;
            }
        }
    }
}
