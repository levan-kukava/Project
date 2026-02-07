using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.UserAccount
{
    public static class UserManager
    {
        public static List<UserInfo> users = new List<UserInfo>
        {
            new UserInfo { Id = 1, UserName = "admin", Email = "admin@example.com", Password = "password123", Age = 30, Balance = 5000 },
            new UserInfo { Id = 2, UserName = "testuser", Email = "testuser@example.com", Password = "qwerty", Age = 25, Balance = 25000 },
            new UserInfo { Id = 3, UserName = "levani", Email = "levan@example.com", Password = "123", Age = 25, Balance = 25000 },
            new UserInfo { Id = 4, UserName = "giorgi", Email = "giorgi@example.com", Password = "456", Age = 25, Balance = 25000 },
            new UserInfo { Id = 5, UserName = "ioane", Email = "ioanee@example.com", Password = "789", Age = 25, Balance = 25000 }

        };

        public static void PrintAllUsers()
        {
            Console.WriteLine("--- User Information ---");
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Username: {user.UserName}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Age: {user.Age}");
                Console.WriteLine($"Balance: {user.Balance:C}"); 
                Console.WriteLine("-----------------------");
            }
        }
    }
}
