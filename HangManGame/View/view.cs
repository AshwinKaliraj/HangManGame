using System;

namespace HangmanGame.View
{
    public class HangmanView
    {
        private string[] HangmanStages = new string[]
        {
            @"",
            @"
   +---+
   |   |
       |
       |
       |
       |
 =========",
            @"
   +---+
   |   |
   O   |
       |
       |
       |
 =========",
            @"
   +---+
   |   |
   O   |
  /|\  |
  / \  |
       |
 ========="
        };

        public void DisplayGameState(string wordHint, char[] currentGuess, int attemptsLeft, char[] guessedLetters)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== HANGMAN GAME =====\n");
            Console.ResetColor();

            Console.Write("Word: ");
            for (int i = 0; i < currentGuess.Length; i++)
            {
                Console.ForegroundColor = currentGuess[i] == '_' ? ConsoleColor.White : ConsoleColor.Green;
                Console.Write(currentGuess[i] + " ");
            }
            Console.WriteLine();

            Console.ResetColor();
            Console.WriteLine($"Hint: {wordHint}");
            Console.WriteLine($"Attempts Left: {attemptsLeft}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Guessed Letters: ");
            foreach (var c in guessedLetters)
                Console.Write(c + " ");
            Console.WriteLine();
            Console.ResetColor();

            int stage = 3 - attemptsLeft;
            stage = Math.Min(stage, HangmanStages.Length - 1);
            Console.WriteLine(HangmanStages[stage]);
        }

        public void ShowWinMessage()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n Congratulations! You guessed the word!");
            Console.ResetColor();
        }

        public void ShowLoseMessage(string word)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n You lost! The word was: " + word);
            Console.ResetColor();
        }
    }
}
