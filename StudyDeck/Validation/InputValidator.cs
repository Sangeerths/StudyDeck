using Spectre.Console;
using StudyDeck.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Channels;
using System.Transactions;

namespace StudyDeck.Validation
{
    public class InputValidator
    {
        public string? ValidateStackName()
        {
            StringBuilder Name = new StringBuilder();
            bool isValid = false;
            while (!isValid)
            {
                AnsiConsole.MarkupLine("[bold yellow]Enter the name of the Stack that you want to Insert... to go back Press ESC");
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                Name.Append(Console.ReadLine());
                if (Name.ToString().Length < 3 || Name.ToString().Length > 50 || string.IsNullOrWhiteSpace(Name.ToString().Trim()))
                {
                    AnsiConsole.MarkupLine("[bold red]Invalid stack name. Please enter a valid stack name (3-50 characters).[/]");
                    Name.Clear();
                }
                else
                {
                    isValid = true;
                }
            }
            return Name.ToString().Trim();

        }

        public FlashCard? ValidateFlashCard()
        {
            FlashCard flashCard = new FlashCard();
            bool isFlash = false;
            while (!isFlash)
            {
                AnsiConsole.MarkupLine("[bold yellow]Enter the Front of the FlashCard... or to go back Press ESC[/]");
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                flashCard.Front = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(flashCard.Front))
                {
                    AnsiConsole.MarkupLine("[bold red]Invalid stack name. Please enter a valid stack name (3-50 characters).[/]");
                    flashCard.Front = "";
                }
                else
                {
                    isFlash = true;
                }
            }
            isFlash = false;
            while (!isFlash)
            {
                AnsiConsole.MarkupLine("[bold yellow]Enter the Back of the FlashCard... or to go back Press ESC[/]");
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                flashCard.Front = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(flashCard.Front))
                {
                    AnsiConsole.MarkupLine("[bold red]Invalid stack name. Please enter a valid stack name (3-50 characters).[/]");
                    flashCard.Back = "";
                }
                else
                {
                    isFlash = true;
                }
            }

            return flashCard;
        }
       
    }

}
