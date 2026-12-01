using System.IO;
using Spectre.Console;
using TaskStatus = Challenger.Models.TaskStatus;
using Challenger.Models;
using Challenger.Services;
using Challenger.UI;

var state = StorageService.Load();
state.ResetTokensIfNeeded();

var expiredCount = 0;
var hasOverdue = state.Tasks.Any(t => t.Status == TaskStatus.Pending && t.IsOverdue);

TaskService taskService;

if (hasOverdue)
{
    taskService = new TaskService(state);
    expiredCount = taskService.CheckAndExpireOverdueTasks();
}
else
{
    taskService = new TaskService(state);
}

var dataPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "Challenger",
    "tasks.json");
var isFirstRun = !File.Exists(dataPath);

var ui = new ConsoleUI(taskService, isFirstRun);

if (expiredCount > 0)
{
    AnsiConsole.Clear();
    var figlet = new FigletText("Challenger")
        .Centered()
        .Color(Color.Green);
    AnsiConsole.Write(figlet);
    AnsiConsole.WriteLine();

    var quote = QuoteService.GetRandomExpiryQuote();
    AnsiConsole.MarkupLine($"[red]{expiredCount} task{(expiredCount == 1 ? "" : "s")} burned while you were away.[/]");
    AnsiConsole.MarkupLine($"[grey]\"{quote}\"[/]");
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
    Console.ReadKey(true);
}

ui.Run();