using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Models
{
    public class FlashCard
    {
        public int Id { get; set; }
        public int StackId { get; set; }
        public string? Question {  get; set; }
        public string? Answer { get; set; }


    }
}
