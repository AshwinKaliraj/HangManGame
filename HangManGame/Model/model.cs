using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HangmanGame.Model
{
    public class HangmanModel
    {
        public string WordToGuess { get; private set; }
        public string Hint { get; private set; }
        public char[] CurrentGuess { get; private set; }
        public List<char> GuessedLetters { get; private set; }
        public int AttemptsRemaining { get; private set; }
        public int MaxAttempts { get; } = 3;

        private static Random rand = new Random();
        private static List<(string Word, string Hint)> allWords = new List<(string, string)>();
        private static HashSet<string> usedWords = new HashSet<string>();
        private static string adminPassword = "ash"; 

        public HangmanModel(string word, string hint)
        {
            WordToGuess = word.ToUpper();
            Hint = hint;
            CurrentGuess = new string('_', WordToGuess.Length).ToCharArray();
            GuessedLetters = new List<char>();
            AttemptsRemaining = MaxAttempts;
        }
        public class AdminModel
        {
            private readonly string csvFile;
            public string AdminPassword { get; private set; } = "ash";

            public AdminModel()
            {
                csvFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "words.csv");
                EnsureCsvExists();
            }

            private void EnsureCsvExists()
            {
                if (!File.Exists(csvFile))
                {
                    File.WriteAllText(csvFile, "Word,Hint\n");
                }
            }

           
            public void AddWord(string word, string hint)
            {
                if (string.IsNullOrWhiteSpace(word) || string.IsNullOrWhiteSpace(hint))
                {
                    Console.WriteLine(" Word and hint cannot be empty!");
                    return;
                }

                File.AppendAllText(csvFile, $"{word.ToUpper()},{hint}\n");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Word & Hint added successfully!");
                Console.ResetColor();
            }

            public void EditWord(string oldWord, string newWord, string newHint)
            {
                var lines = File.ReadAllLines(csvFile).ToList();
                bool found = false;

                for (int i = 1; i < lines.Count; i++)
                {
                    var parts = lines[i].Split(',');
                    if (parts[0].Equals(oldWord, StringComparison.OrdinalIgnoreCase))
                    {
                        lines[i] = $"{newWord.ToUpper()},{newHint}";
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    File.WriteAllLines(csvFile, lines);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" Word updated successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Word not found!");
                }
                Console.ResetColor();
            }

            public void DeleteWord(string word)
            {
                var lines = File.ReadAllLines(csvFile).ToList();
                int initialCount = lines.Count;

                lines = lines.Where((line, index) =>
                    index == 0 || !line.StartsWith(word, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                if (lines.Count < initialCount)
                {
                    File.WriteAllLines(csvFile, lines);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" Word deleted successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Word not found!");
                }
                Console.ResetColor();
            }

            public void DisplayAllWords()
            {
                var lines = File.ReadAllLines(csvFile);
                Console.WriteLine("\n Current Words in CSV:");
                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 2)
                        Console.WriteLine($"- {parts[0]} : {parts[1]}");
                }
            }

            public List<(string Word, string Hint)> GetAllWords()
            {
                var lines = File.ReadAllLines(csvFile).Skip(1);
                return lines.Select(l =>
                {
                    var parts = l.Split(',');
                    return (parts[0], parts[1]);
                }).ToList();
            }

         
            public string ReadPassword()
            {
                string password = "";
                ConsoleKeyInfo key;

                do
                {
                    key = Console.ReadKey(intercept: true);

                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        password += key.KeyChar;
                        Console.Write("*");
                    }
                } while (key.Key != ConsoleKey.Enter);

                Console.WriteLine();
                return password;
            }
        }
    

        
        public static void EnsureCsvExists(string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "Word,Hint\n");
        }

        public static void AddWord(string filePath, string word, string hint)
        {
            if (string.IsNullOrWhiteSpace(word) || string.IsNullOrWhiteSpace(hint))
            {
                Console.WriteLine(" Word and hint cannot be empty!");
                return;
            }
            File.AppendAllText(filePath, $"{word.ToUpper()},{hint}\n");
            Console.WriteLine(" Word & Hint added successfully!");
        }

        public static void EditWord(string filePath, string oldWord, string newWord, string newHint)
        {
            var lines = File.ReadAllLines(filePath).ToList();
            bool found = false;

            for (int i = 1; i < lines.Count; i++)
            {
                var parts = lines[i].Split(',');
                if (parts[0].Equals(oldWord, StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = $"{newWord.ToUpper()},{newHint}";
                    found = true;
                    break;
                }
            }

            if (found)
            {
                File.WriteAllLines(filePath, lines);
                Console.WriteLine(" Word updated successfully!");
            }
            else
            {
                Console.WriteLine(" Word not found!");
            }
        }

        public static void DeleteWord(string filePath, string word)
        {
            var lines = File.ReadAllLines(filePath).ToList();
            int initialCount = lines.Count;

            lines = lines.Where((line, index) =>
                index == 0 || !line.StartsWith(word, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (lines.Count < initialCount)
            {
                File.WriteAllLines(filePath, lines);
                Console.WriteLine(" Word deleted successfully!");
            }
            else
            {
                Console.WriteLine(" Word not found!");
            }
        }

        public static void DisplayAllWords(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            Console.WriteLine("\n Current Words in CSV:");
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                if (parts.Length >= 2)
                    Console.WriteLine($"- {parts[0]} : {parts[1]}");
            }
        }

       
        public static void LoadWordsFromCSV(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("CSV file not found!", filePath);

            allWords.Clear();
            usedWords.Clear();

            var lines = File.ReadAllLines(filePath)
                            .Skip(1)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .Select(line => line.Split(','))
                            .Where(parts => parts.Length >= 2)
                            .Select(parts => (parts[0].Trim(), parts[1].Trim()))
                            .ToList();

            allWords.AddRange(lines);
        }

        public static (string word, string hint) GetRandomWord(string filePath)
        {
            if (allWords.Count == 0)
                LoadWordsFromCSV(filePath);

            if (usedWords.Count == allWords.Count)
                usedWords.Clear();

            var remaining = allWords.Where(w => !usedWords.Contains(w.Word.ToUpper())).ToList();
            if (remaining.Count == 0)
                remaining = new List<(string, string)>(allWords);

            var selected = remaining[rand.Next(remaining.Count)];
            usedWords.Add(selected.Word.ToUpper());

            return selected;
        }

        public bool GuessLetter(char letter)
        {
            letter = char.ToUpper(letter);

            if (GuessedLetters.Contains(letter))
                return false;

            GuessedLetters.Add(letter);

            if (WordToGuess.Contains(letter))
            {
                for (int i = 0; i < WordToGuess.Length; i++)
                    if (WordToGuess[i] == letter)
                        CurrentGuess[i] = letter;

                AttemptsRemaining = MaxAttempts;
                return true;
            }
            else
            {
                AttemptsRemaining--;
                return false;
            }
        }


        public bool IsWordGuessed() => !CurrentGuess.Contains('_');
        public bool IsGameOver() => AttemptsRemaining <= 0;

       
        public static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        public static bool VerifyAdminPassword(string password)
        {
            return password == adminPassword;
        }
    }
}
