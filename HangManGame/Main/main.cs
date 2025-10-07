using HangmanGame.Controller;
using HangmanGame.Model;
using HangmanGame.View;
using System;
using System.IO;

namespace HangmanGame.Main
{
    class Program
    {
        static void Main(string[] args)
        {
            string csvFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "words.csv");
            HangmanModel.EnsureCsvExists(csvFile);

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== Welcome to Hangman Game =====\n");
                Console.ResetColor();

                Console.WriteLine("Select Mode:\n1. Admin\n2. User\n3. Exit");
                string mode = Console.ReadLine();

                if (mode == "1")
                {
                    Console.Write("Enter Admin Password: ");
                    string password = HangmanModel.ReadPassword();

                    if (HangmanModel.VerifyAdminPassword(password))
                        RunAdminMode(csvFile);
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Incorrect password! Returning to main menu...");
                        Console.ResetColor();
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else if (mode == "2")
                {
                    RunUserMode(csvFile);
                }
                else if (mode == "3")
                {
                    Console.WriteLine("Exiting game. Goodbye!");
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid option! Try again.");
                    Console.ResetColor();
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void RunAdminMode(string csvFile)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n--- Admin Menu ---");
                Console.ResetColor();
                Console.WriteLine("1. Add Word");
                Console.WriteLine("2. Edit Word");
                Console.WriteLine("3. Delete Word");
                Console.WriteLine("4. Display Words");
                Console.WriteLine("5. Exit to Main Menu");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Word: ");
                        string word = Console.ReadLine();
                        Console.Write("Enter Hint: ");
                        string hint = Console.ReadLine();
                        HangmanModel.AddWord(csvFile, word, hint);
                        break;
                    case "2":
                        Console.Write("Enter Word to Edit: ");
                        string oldWord = Console.ReadLine();
                        Console.Write("Enter New Word: ");
                        string newWord = Console.ReadLine();
                        Console.Write("Enter New Hint: ");
                        string newHint = Console.ReadLine();
                        HangmanModel.EditWord(csvFile, oldWord, newWord, newHint);
                        break;
                    case "3":
                        Console.Write("Enter Word to Delete: ");
                        string delWord = Console.ReadLine();
                        HangmanModel.DeleteWord(csvFile, delWord);
                        break;
                    case "4":
                        HangmanModel.DisplayAllWords(csvFile);
                        break;
                    case "5":
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option!");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void RunUserMode(string csvFile)
        {
            HangmanModel.LoadWordsFromCSV(csvFile);

            bool playAgain = true;
            while (playAgain)
            {
                var (word, hint) = HangmanModel.GetRandomWord(csvFile);
                var model = new HangmanModel(word, hint);
                var view = new HangmanView();
                var controller = new UserController(model, view);

                playAgain = controller.StartGame();
            }
        }
    }
}
