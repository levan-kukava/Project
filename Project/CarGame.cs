

using System;
using System.Collections.Generic;
using System.Threading;

namespace Project.Run
{
    public class CarGame
    {
        public static void StartGame()
        {
            int carX = 20;
            int roadWidth = 40;
            bool gameOver = false;
            int score = 0;
            Random rand = new Random();
            List<(int X, int Y)> obstacles = new List<(int X, int Y)>();
            obstacles.Add((rand.Next(2, roadWidth - 6), 0));

            Console.CursorVisible = false;

            while (!gameOver)
            {
                Console.Clear();
                DrawRoad(roadWidth);
                DrawCar(carX);
                DrawObstacles(obstacles);

                
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.LeftArrow && carX > 2) carX--;
                    if (key == ConsoleKey.RightArrow && carX < roadWidth - 6) carX++;
                }

                
                for (int i = 0; i < obstacles.Count; i++)
                {
                    var obs = obstacles[i];
                    obs.Y++;
                    obstacles[i] = obs;

                    if (obs.Y + 3 >= 16 && obs.Y <= 19)
                    {
                        if (obs.X >= carX - 2 && obs.X <= carX + 4)
                        {
                            gameOver = true;
                        }
                    }
                }

                
                if (obstacles[obstacles.Count - 1].Y > 3)
                {
                    obstacles.Add((rand.Next(2, roadWidth - 6), 0));
                    score++;
                }

                
                obstacles.RemoveAll(o => o.Y > 19);

                Thread.Sleep(120);
            }

            Console.Clear();
            Console.WriteLine(" GAME OVER ");
            Console.WriteLine("Your score: " + score);
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void DrawRoad(int width)
        {
            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == 0 || x == width - 1)
                        Console.Write("|");
                    else if (x == width / 2 && y % 2 == 0)
                        Console.Write("|");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        static void DrawCar(int carX)
        {
            Console.SetCursorPosition(carX, 16); Console.Write("  __");
            Console.SetCursorPosition(carX, 17); Console.Write(" /--\\");
            Console.SetCursorPosition(carX, 18); Console.Write("| [] |");
            Console.SetCursorPosition(carX, 19); Console.Write(" \\__/");
        }

        static void DrawObstacles(List<(int X, int Y)> obstacles)
        {
            foreach (var obs in obstacles)
            {
                if (obs.Y < 20)
                {
                    Console.SetCursorPosition(obs.X, obs.Y); Console.Write(" __");
                    Console.SetCursorPosition(obs.X, obs.Y + 1); Console.Write("/##\\");
                    Console.SetCursorPosition(obs.X, obs.Y + 2); Console.Write("|##|");
                    Console.SetCursorPosition(obs.X, obs.Y + 3); Console.Write("\\__/");
                }
            }
        }
    }
}

