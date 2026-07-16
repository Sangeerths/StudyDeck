using Spectre.Console;
using StudyDeck.Database;
using StudyDeck.Models;
using StudyDeck.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Services
{
    internal class FlashCardService
    {
        private readonly InputValidator _validator;
        private readonly StackService _stackService;
        private readonly DbSession _dbSession;
        public FlashCardService()
        {
            _validator = new InputValidator();
            _stackService = new StackService();
            _dbSession = new DbSession();
        }

        public void InsertFlashCard(string stackName)
        {
            FlashCard flashCard = _validator.ValidateFlashCard();
            if(flashCard == null )
            {
                AnsiConsole.WriteLine("[red]Flash Card Inserstion Unsuccessful, Please try again");
            }
            else
            {

            } 
        }

        public void DeleteFlashCard(string stackName, int flashcardId)
        {

        }

        public void UpdateFlashCard()
        {
            
        }
    }
}
