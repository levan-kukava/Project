using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.UserAccount
{
    public class Register : UserInfo
    {
        
         public static void Signup()
        {
            Console.WriteLine("Enter Username:");
            string usernameInput = Console.ReadLine();

            if (UserManager.users.Any(u => u.UserName.Equals(usernameInput, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("This username is already taken. Please choose a different one.");
                return;
            }

            Console.WriteLine("Enter Password:");
            string passwordInput = Console.ReadLine();

            Console.WriteLine("Enter Email:");
            string emailInput = Console.ReadLine();

            Console.WriteLine("Enter Age:");

            int ageInput = int.Parse(Console.ReadLine());

            if (ageInput < 18)
            {
                Console.WriteLine("You're not an adult, so unfortunately you can't create an account.");
                return;
            }

            int newId = UserManager.users.Count > 0 ? UserManager.users.Max(u => u.Id) + 1 : 1;

            UserInfo newUser = new UserInfo
            {
                Id = newId,
                UserName = usernameInput,
                Password = passwordInput,
                Email = emailInput,
                Age = ageInput,
            };

            UserManager.users.Add(newUser);

            DataStorage.SaveUserInfo(newUser);

            Console.WriteLine("Account created successfully!");
        }

        

    }

}

