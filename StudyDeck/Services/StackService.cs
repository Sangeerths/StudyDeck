using Spectre.Console;
using StudyDeck.Database;
using StudyDeck.Validation;
using System;
using System.Collections.Generic;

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
            string? stackName = _validator.ValidateStackName();
            if (stackName == null)
            {
                AnsiConsole.MarkupLine("[bold red]Insertion operation Failed..[/]");
                return;
            }

            if (_db.IsStackExists(stackName) > 0)
            {
                AnsiConsole.MarkupLine($"[bold red]Stack '{stackName}' already exists.[/]");
                return;
            }

            _db.InsertStack(stackName);
            AnsiConsole.MarkupLine($"[bold green]Stack '{stackName}' inserted successfully![/]");
        }

        public void DeleteStack()
        {
            string? stackName = _validator.ValidateStackName();
            if (stackName == null)
            {
                AnsiConsole.MarkupLine("[bold red]Deletion operation Failed..[/]");
                return;
            }

            if (_db.IsStackExists(stackName) > 0)
            {
                _db.DeleteStack(stackName);
                AnsiConsole.MarkupLine($"[bold green]Stack '{stackName}' deleted successfully![/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[bold red]Stack '{stackName}' does not exist.[/]");
            }
        }

        public void UpdateStack()
        {
            string? oldName = _validator.ValidateStackName();
            if (oldName == null)
            {
                AnsiConsole.MarkupLine("[bold red]Update operation Failed..[/]");
                return;
            }

            if (_db.IsStackExists(oldName) <= 0)
            {
                AnsiConsole.MarkupLine($"[bold red]Stack '{oldName}' does not exist.[/]");
                return;
            }

            string? newName = _validator.ValidateStackName();
            if (newName == null)
            {
                AnsiConsole.MarkupLine("[bold red]Update operation Failed..[/]");
                return;
            }

            if (_db.IsStackExists(newName) > 0)
            {
                AnsiConsole.MarkupLine($"[bold red]Stack '{newName}' already exists.[/]");
                return;
            }

            _db.UpdateStack(oldName, newName);
            AnsiConsole.MarkupLine($"[bold green]Stack '{oldName}' renamed to '{newName}'.[/]");
        }

        public void ViewAllStacks()
        {
            List<string> stacks = _db.GetAllStacks();

            if (stacks.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No stacks found.[/]");
                return;
            }

            var table = new Table().AddColumn("Stack Name");
            foreach (var stack in stacks)
                table.AddRow(stack);

            AnsiConsole.Write(table);
        }
    }
}