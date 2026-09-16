using System;
using System.Collections.Generic;
using System.IO;

namespace AnimeApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> animes = new List<string>();

            string option = "";

            while (option != "0")
            {
                Console.Clear();

                Console.WriteLine("=== ANIME LIST ===");
                Console.WriteLine();
                Console.WriteLine("1 - Show list");
                Console.WriteLine("2 - Add anime");
                Console.WriteLine("3 - Remove anime");
                Console.WriteLine("0 - Exit");

                Console.Write("\nChoose an option: ");
                option = Console.ReadLine();

                if (option == "1")
                {
                    Console.Clear();

                    Console.WriteLine("=== MY ANIMES ===");
                    Console.WriteLine();

                    foreach (string anime in animes)
                    {
                        Console.WriteLine(anime);
                    }

                    Console.ReadKey();
                }

                if (option == "2")
                {
                    Console.Write("\nEnter the anime name: ");

                    string anime = Console.ReadLine();

                    animes.Add(anime);

                    File.WriteAllLines("animes.md", animes);

                    Console.WriteLine("\nAnime added!");

                    Console.ReadKey();
                }

                if (option == "3")
                {
                    Console.Write("\nEnter the anime name: ");

                    string anime = Console.ReadLine();

                    animes.Remove(anime);

                    File.WriteAllLines("animes.md", animes);

                    Console.WriteLine("\nAnime removed!");

                    Console.ReadKey();
                }
            }
        }
    }
}