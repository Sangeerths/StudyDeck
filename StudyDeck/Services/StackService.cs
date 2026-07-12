using Spectre.Console;
using StudyDeck.Database;
using StudyDeck.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Services
{
    public class StackService
    {
        private readonly DbSession _db;
        private readonly InputValidator _validator = new InputValidator();
        public StackService()
        {
            _db = new DbSession();
        }

        public void InsertStack()
        {

            AnsiConsole.MarkupLine("[bold yellow]Enter the name of the Stack that you want to insert");
            StringBuilder Name = new StringBuilder();
            Name.Append(AnsiConsole.Ask<string>("Stack Name: "));
            
           
            string stackName = Name.ToString().Trim();
            _db.InsertStack(stackName);
            AnsiConsole.MarkupLine($"[bold green]Stack '{stackName}' inserted successfully![/]");
        }

        public void DeleteStack()
        {
            AnsiConsole.MarkupLine("[bold yellow]Enter the name of the Stack that you want to delete");
            StringBuilder Name = new StringBuilder();
            Name.Append(AnsiConsole.Ask<string>("Stack Name: "));
            while(!_validator.ValidateStackName(Name.ToString()))
            {
                AnsiConsole.MarkupLine("[bold red]Invalid stack name. Please enter a valid stack name (3-50 characters).[/]");
                Name.Clear();
                Name.Append(AnsiConsole.Ask<string>("Stack Name: "));
            }

            
        }

        }
    }

