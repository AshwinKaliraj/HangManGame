using System;
using HangmanGame.Model;
using HangmanGame.View;

namespace HangmanGame.Controller
{
    public class UserController
    {
        private HangmanModel model;
        private HangmanView view;

        public UserController(HangmanModel m, HangmanView v)
        {
            model = m;
            view = v;
        }

        public bool StartGame()
        {
            while (!model.IsWordGuessed() && !model.IsGameOver())
            {
                view.DisplayGameState(model.Hint, model.CurrentGuess, model.AttemptsRemaining, model.GuessedLetters.ToArray());

                Console.Write("Enter a letter: ");
                char input = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (model.GuessedLetters.Contains(input))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(" You already guessed that letter!");
                    Console.ResetColor();
                    continue;
                }

                bool correct = model.GuessLetter(input);

                if (correct)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.ResetColor();
            }

            view.DisplayGameState(model.Hint, model.CurrentGuess, model.AttemptsRemaining, model.GuessedLetters.ToArray());

            if (model.IsWordGuessed())
            {
                view.ShowWinMessage();
                return true; 
            }
            else
            {
                view.ShowLoseMessage(model.WordToGuess);
                return AskPlayAgain();
            }
        }

        private bool AskPlayAgain()
        {
            Console.Write("\nDo you want to play a new game? (Y/N): ");
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Y)
            {
                Console.WriteLine(" Starting a new game...");
                return true;
            }
            else
            {
                Console.WriteLine(" Quitting the game :(");
                Environment.Exit(0);
                return false;
            }
        }
    }
}
