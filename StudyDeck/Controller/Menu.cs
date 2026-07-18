using Spectre.Console;
using StudyDeck.Services;

public class Menu
{
    private readonly FlashCardService _flashCardService;
    private readonly StackService _stackService;

    private enum MainMenuOption
    {
        ManageStacks,
        ManageFlashCards,
        StudySession,
        ViewStudySession,
        Exit
    }

    private enum StackMenuOption
    {
        Insert,
        Delete,
        Update,
        ViewAll,
        GoBack
    }

    private enum FlashCardMenuOption
    {
        Insert,
        Delete,
        Update,
        ViewAll,
        GoBack
    }
    private T PromptEnum<T>(string title, params (string Label, T Value)[] options) where T : struct
    {
        var labels = new List<string>();
        var map = new Dictionary<string, T>();

        foreach (var (label, value) in options)
        {
            labels.Add(label);
            map[label] = value;
        }

        string selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .AddChoices(labels));   

        return map[selected];
    }

    public Menu() 
    {
        _flashCardService = new FlashCardService();
        _stackService = new StackService();
    }

    public void Start()
    {
        var running = true;

        while (running)
        {
            var choice = PromptEnum<MainMenuOption>(
                "Choose your operation:",
                ("Manage Stacks", MainMenuOption.ManageStacks),
                ("Manage FlashCards", MainMenuOption.ManageFlashCards),
                ("Study Session", MainMenuOption.StudySession),
                ("View Study Session", MainMenuOption.ViewStudySession),
                ("Exit", MainMenuOption.Exit));

            switch (choice)
            {
                case MainMenuOption.ManageStacks:
                    ManageStacksMenu();
                    break;
                case MainMenuOption.ManageFlashCards:
                    ManageFlashCardsMenu();
                    break;
                case MainMenuOption.StudySession:
                    RunStudySession();
                    break;
                case MainMenuOption.ViewStudySession:
                    ViewStudySession();
                    break;
                case MainMenuOption.Exit:
                    running = false;
                    break;
            }
        }

        AnsiConsole.MarkupLine("[grey]Goodbye![/]");
    }

    private void ManageStacksMenu()
    {
        var inSubMenu = true;

        while (inSubMenu)
        {
            var choice = PromptEnum<StackMenuOption>(
                "Choose Stack Operation:",
                ("Insert Stack", StackMenuOption.Insert),
                ("Delete Stack", StackMenuOption.Delete),
                ("Update Stack", StackMenuOption.Update),
                ("View All Stacks", StackMenuOption.ViewAll),
                ("Go Back", StackMenuOption.GoBack));

            try
            {
                switch (choice)
                {
                    case StackMenuOption.Insert:
                        _stackService.InsertStack();
                        break;
                    case StackMenuOption.Delete:
                        _stackService.DeleteStack();
                        break;
                    case StackMenuOption.Update:
                        _stackService.UpdateStack();
                        break;
                    case StackMenuOption.ViewAll:
                        _stackService.ViewAllStacks();
                        break;
                    case StackMenuOption.GoBack:
                        inSubMenu = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] {ex.Message}");
            }
        }
    }

    private void ManageFlashCardsMenu()
    {
        var inSubMenu = true;

        while (inSubMenu)
        {
            var choice = PromptEnum<FlashCardMenuOption>(
                "Choose FlashCard Operation:",
                ("Insert FlashCard", FlashCardMenuOption.Insert),
                ("Delete FlashCard", FlashCardMenuOption.Delete),
                ("Update FlashCard", FlashCardMenuOption.Update),
                ("View All FlashCards", FlashCardMenuOption.ViewAll),
                ("Go Back", FlashCardMenuOption.GoBack));

            try
            {
                switch (choice)
                {
                    case FlashCardMenuOption.Insert:
                        InsertFlashCard();
                        break;
                    case FlashCardMenuOption.Delete:
                        DeleteFlashCard();
                        break;
                    case FlashCardMenuOption.Update:
                        UpdateFlashCard();
                        break;
                    case FlashCardMenuOption.ViewAll:
                        ViewAllFlashCards();
                        break;
                    case FlashCardMenuOption.GoBack:
                        inSubMenu = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] {ex.Message}");
            }
        }
    }

}
}