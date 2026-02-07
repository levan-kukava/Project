using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.UserAccount
{
    public class DataStorage
    {
        public static void SaveUserInfo(UserInfo userInfo)
        {
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NewUsers");
            string filePath = Path.Combine(directoryPath, "New-Registered-Users.json");

            try
            {
                
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                
                string jsonString = JsonSerializer.Serialize(userInfo);

                
                File.AppendAllText(filePath, jsonString + Environment.NewLine);

                Console.WriteLine($"User details saved to '{filePath}'.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"An I/O error occurred: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

    }
}
