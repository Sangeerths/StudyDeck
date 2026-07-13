using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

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
                if (Name.ToString().Length < 3 || Name.ToString().Length > 50)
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

        public bool IsValidStackName(string stackName)
        {
            if (string.IsNullOrWhiteSpace(stackName) || stackName.Length < 3 || stackName.Length > 50)
            {
                return false;
            }
            return true;
        }
    }

}
