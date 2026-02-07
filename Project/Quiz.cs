
namespace Project
{
    public class Quiz
    {
        public static void StartQuiz()
        {
            Console.Clear();
            Console.WriteLine("Welcome to the Car Quiz!");
            Console.WriteLine("--------------------------\n");
            int score = 0;

            Console.WriteLine("Question 1: Which car manufacturer produces the Mustang?");
            Console.WriteLine("a) Ford");
            Console.WriteLine("b) Chevrolet");
            Console.WriteLine("c) Dodge");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer1 = Console.ReadLine()?.ToLower();
            if (answer1 == "a")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is a).\n");
            }

            Console.WriteLine("Question 2: What is the official name of the 'VW Beetle'?");
            Console.WriteLine("a) Volkswagen Type 1");
            Console.WriteLine("b) Volkswagen Beetle");
            Console.WriteLine("c) Volkswagen Bug");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer2 = Console.ReadLine()?.ToLower();
            if (answer2 == "a")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is a).\n");
            }

            Console.WriteLine("Question 3: Which country is the headquarters of Toyota located in?");
            Console.WriteLine("a) South Korea");
            Console.WriteLine("b) Germany");
            Console.WriteLine("c) Japan");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer3 = Console.ReadLine()?.ToLower();
            if (answer3 == "c")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is c).\n");
            }

            Console.WriteLine("Question 4: What does SUV stand for?");
            Console.WriteLine("a) Super Utility Vehicle");
            Console.WriteLine("b) Sport Utility Vehicle");
            Console.WriteLine("c) Street Urban Vehicle");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer4 = Console.ReadLine()?.ToLower();
            if (answer4 == "b")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is b).\n");
            }

            Console.WriteLine("Question 5: Which company makes the '911' sports car?");
            Console.WriteLine("a) Lamborghini");
            Console.WriteLine("b) Porsche");
            Console.WriteLine("c) Ferrari");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer5 = Console.ReadLine()?.ToLower();
            if (answer5 == "b")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is b).\n");
            }

            Console.WriteLine("Question 6: What is a car's radiator used for?");
            Console.WriteLine("a) Heating the car's interior");
            Console.WriteLine("b) Cooling the engine");
            Console.WriteLine("c) Powering the radio");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer6 = Console.ReadLine()?.ToLower();
            if (answer6 == "b")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is b).\n");
            }

            Console.WriteLine("Question 7: Which of these is a luxury car brand?");
            Console.WriteLine("a) Kia");
            Console.WriteLine("b) Honda");
            Console.WriteLine("c) BMW");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer7 = Console.ReadLine()?.ToLower();
            if (answer7 == "c")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is c).\n");
            }

            Console.WriteLine("Question 8: What type of engine uses a spark plug?");
            Console.WriteLine("a) Diesel engine");
            Console.WriteLine("b) Electric motor");
            Console.WriteLine("c) Gasoline engine");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer8 = Console.ReadLine()?.ToLower();
            if (answer8 == "c")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is c).\n");
            }

            Console.WriteLine("Question 9: What is the main purpose of an alternator?");
            Console.WriteLine("a) To charge the car battery");
            Console.WriteLine("b) To cool the engine");
            Console.WriteLine("c) To power the brakes");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer9 = Console.ReadLine()?.ToLower();
            if (answer9 == "a")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is a).\n");
            }

            Console.WriteLine("Question 10: What is the world's best-selling electric car?");
            Console.WriteLine("a) Tesla Model 3");
            Console.WriteLine("b) Nissan Leaf");
            Console.WriteLine("c) Chevrolet Bolt");
            Console.Write("Enter your answer (a, b, or c): ");
            string answer10 = Console.ReadLine()?.ToLower();
            if (answer10 == "a")
            {
                Console.WriteLine("Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is a).\n");
            }

            Console.WriteLine("--------------------------");
            Console.WriteLine($"Quiz complete! You scored {score} out of 10.");
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
    }
}
