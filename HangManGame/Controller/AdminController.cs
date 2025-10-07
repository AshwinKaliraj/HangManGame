using HangmanGame.Model;
using System;
using static HangmanGame.Model.HangmanModel;

namespace HangmanGame.Controller
{
    public class AdminController
    {
        private AdminModel model;

        public AdminController(AdminModel m)
        {
            model = m;
        }

        public void AddWord(string word, string hint) => model.AddWord(word, hint);
        public void EditWord(string oldWord, string newWord, string newHint) => model.EditWord(oldWord, newWord, newHint);
        public void DeleteWord(string word) => model.DeleteWord(word);
        public void DisplayAllWords() => model.DisplayAllWords();

        public bool CheckPassword()
        {
            Console.Write("Enter Admin Password: ");
            string entered = model.ReadPassword();
            return entered == model.AdminPassword;
        }
    }
}

