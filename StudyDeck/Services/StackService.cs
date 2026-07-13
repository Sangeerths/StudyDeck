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

            string? stackName = _validator.ValidateStackName();
            if (_validator.IsValidStackName(stackName))
            {
                
                _db.InsertStack(stackName);
                AnsiConsole.MarkupLine($"[bold green]Stack '{stackName}' inserted successfully![/]");

            }
            else
            {
                AnsiConsole.MarkupLine($"[bold red]Insertion operation Failed..[/]");
                return;
            }
                
        }

        public void DeleteStack()
        {
            string? stackName = _validator.ValidateStackName();
            if (_validator.IsValidStackName(stackName))
            {
                int count = _db.IsStackExists(stackName);
                if (count >0)
                {
                    _db.DeleteStack(stackName);
                    AnsiConsole.MarkupLine($"[bold green]Stack '{stackName}' deleted successfully![/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"[bold red]Stack '{stackName}' does not exist.[/]");
                }
            }
            else
            {
                AnsiConsole.MarkupLine($"[bold red]Deletion operation Failed..[/]");
                return;
            }
        }

         

        }
    }

