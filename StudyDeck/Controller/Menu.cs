using Spectre.Console;
using Spectre.Console.Rendering;
using StudyDeck.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Controller
{
    public class Menu
    {
        private readonly FlashCardService _flashCardService;
        private readonly StackService _stackService;

        public Menu()
        {
            _flashCardService = new FlashCardService();
            _stackService = new StackService();
        }

        public void Start()
        {
            bool isStart = true;

            while (isStart)
            {
                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Choose your operation:").AddChoices(new[]
                {
                   "Manage Stacks",
                   "Manage FlashCards",
                   "Study Session",
                   "View Study Session",
                   "Exit"
               }));

                switch(choice)
                {
                    case "Manage Stacks":
                        string stack = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Choose Stack Operation: ").AddChoices(new[]
                        {
                            "Insert Stack",
                            "Delete Stack",
                            "Update Stack",
                            "View All Stacks",
                            "Go Back"
                        }));
                        switch(stack)
                        {
                            case "Insert Stack":
                                break;
                            case "Delete Stack":
                                break;
                            case "Update Stack":
                                break;
                            case "View All Stacks":
                                break;
                            case "Go Back":
                                break;
                        }
                        break;
                    case "Manage FlashCards":
                        break;
                }
            }
        }


    }
}
