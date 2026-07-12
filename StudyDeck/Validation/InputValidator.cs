using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Validation
{
    public class InputValidator
    {
        public string? ValidateStackName(string stackName)
        {
            StringBuilder Name = new StringBuilder();
            bool isValid = false;
            while(!isValid)
            {
                AnsiConsole.MarkupLine("[bold yellow]Enter the name of the Stack that you want to Insert... to go back Press ESC");
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                Name.Append(AnsiConsole.Ask<string>("Stack Name: "));
                if(Name.ToString().Length < 3 || Name.ToString().Length > 50 )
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

        
    }

}
