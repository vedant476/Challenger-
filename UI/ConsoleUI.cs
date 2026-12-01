using System;
using System.Linq;
using Spectre.Console;
using TaskStatus = Challenger.Models.TaskStatus;
using Challenger.Models;
using Challenger.Services;

namespace Challenger.UI;

public sealed class ConsoleUI
{
    private readonly TaskService _taskService;
    private readonly bool _isFirstRun;

    public ConsoleUI(TaskService taskService, bool isFirstRun)
    {
        _taskService = taskService;
        _isFirstRun = isFirstRun;
    }

    public void Run()
    {
        if (_isFirstRun)
        {
            ShowStartupScreen();
        }

        while (true)
        {
            ShowMainScreen();
            var choice = ShowMainMenu();
            HandleChoice(choice);
        }
    }

    private void ShowStartupScreen()
    {
        AnsiConsole.Clear();
        var figlet = new FigletText("Challenger")
            .Centered()
            .Color(Color.Green);
        AnsiConsole.Write(figlet);
        AnsiConsole.WriteLine();

        var quote = QuoteService.GetRandomStartupQuote();
        AnsiConsole.MarkupLine($"[grey]\"{quote}\"[/]");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    private void ShowMainScreen()
    {
        AnsiConsole.Clear();

        var figlet = new FigletText("Challenger")
            .Centered()
            .Color(Color.Green);
        AnsiConsole.Write(figlet);
        AnsiConsole.WriteLine();

        ShowStatsLine();
        AnsiConsole.WriteLine();

        ShowTaskTable();
        AnsiConsole.WriteLine();
    }

    private void ShowStatsLine()
    {
        var tokens = _taskService.GetTokensLeft();
        var streak = _taskService.GetCurrentStreak();
        var bestStreak = _taskService.GetBestStreak();
        var (completed, expired, rate) = _taskService.GetStats();

        var stats = new[]
        {
            $"Streak: [green]{streak}[/] (Best: [green]{bestStreak}[/])",
            $"Tokens: [yellow]{tokens}/2[/]",
            $"Completed: [green]{completed}[/]  Expired: [red]{expired}[/]  Rate: [cyan]{rate:F0}%[/]"
        };

        AnsiConsole.MarkupLine(string.Join("   ", stats));
    }

    private void ShowTaskTable()
    {
        var tasks = _taskService.GetAllTasks();
        if (tasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]No tasks. Add one to start.[/]");
            return;
        }

        var table = new Table()
            .RoundedBorder()
            .BorderColor(Color.Grey)
            .AddColumn(new TableColumn("ID").Centered().Width(4))
            .AddColumn(new TableColumn("Task").LeftAligned())
            .AddColumn(new TableColumn("Status").Centered().Width(12))
            .AddColumn(new TableColumn("Time Left").Centered().Width(14));

        foreach (var task in tasks)
        {
            var (statusText, statusColor) = GetStatusDisplay(task);
            var timeLeft = GetTimeLeftDisplay(task);
            var timeColor = GetTimeLeftColor(task);

            table.AddRow(
                task.Id.ToString(),
                Markup.Escape(task.Title),
                $"[{statusColor}]{statusText}[/]",
                $"[{timeColor}]{timeLeft}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    private static (string Text, string Color) GetStatusDisplay(TaskItem task)
    {
        return task.Status switch
        {
            TaskStatus.Pending => ("Pending", "green"),
            TaskStatus.Completed => ("✓ Done", "green"),
            TaskStatus.Expired => ("✗ Expired", "red"),
            _ => ("Unknown", "grey")
        };
    }

    private static string GetTimeLeftDisplay(TaskItem task)
    {
        if (task.Status == TaskStatus.Completed)
        {
            return "—";
        }

        if (task.Status == TaskStatus.Expired)
        {
            return "00:00:00";
        }

        var remaining = task.TimeRemaining;
        if (remaining <= TimeSpan.Zero)
        {
            return "00:00:00";
        }

        var display = remaining.ToString(@"hh\:mm\:ss");
        
        if (task.ProgressPercent >= 80)
        {
            display += " ⚠";
        }

        return display;
    }

    private static string GetTimeLeftColor(TaskItem task)
    {
        if (task.Status != TaskStatus.Pending)
        {
            return "grey";
        }

        var progress = task.ProgressPercent;

        if (progress >= 80)
        {
            return "red";
        }
        if (progress >= 50)
        {
            return "yellow";
        }
        return "green";
    }

    private string ShowMainMenu()
    {
        var choices = new[]
        {
            "Add task",
            "View all",
            "View pending",
            "View completed",
            "View expired",
            "Complete task",
            "Revive task",
            "Delete task",
            "Stats",
            "Quit"
        };

        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[grey]Select action[/]")
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .AddChoices(choices));
    }

    private void HandleChoice(string choice)
    {
        switch (choice)
        {
            case "Add task":
                HandleAddTask();
                break;
            case "View all":
                HandleViewTasks(null);
                break;
            case "View pending":
                HandleViewTasks(TaskStatus.Pending);
                break;
            case "View completed":
                HandleViewTasks(TaskStatus.Completed);
                break;
            case "View expired":
                HandleViewTasks(TaskStatus.Expired);
                break;
            case "Complete task":
                HandleCompleteTask();
                break;
            case "Revive task":
                HandleReviveTask();
                break;
            case "Delete task":
                HandleDeleteTask();
                break;
            case "Stats":
                HandleShowStats();
                break;
            case "Quit":
                Environment.Exit(0);
                break;
        }
    }

    private void HandleAddTask()
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[green]Add Task[/]");
        AnsiConsole.WriteLine();

        var title = AnsiConsole.Prompt(
            new TextPrompt<string>("Title:")
                .PromptStyle("green")
                .ValidationErrorMessage("[red]Title cannot be empty[/]")
                .Validate(t =>
                {
                    if (string.IsNullOrWhiteSpace(t))
                    {
                        return ValidationResult.Error("Title cannot be empty");
                    }
                    return ValidationResult.Success();
                }));

        var minutes = AnsiConsole.Prompt(
            new TextPrompt<int>("Time limit (minutes):")
                .PromptStyle("green")
                .ValidationErrorMessage("[red]Enter a positive number[/]")
                .Validate(m =>
                {
                    if (m <= 0)
                    {
                        return ValidationResult.Error("Minutes must be positive");
                    }
                    return ValidationResult.Success();
                }));

        var id = _taskService.AddTask(title, minutes);
        AnsiConsole.MarkupLine($"[green]Task added (ID: {id})[/]");
        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }

    private void HandleViewTasks(TaskStatus? filter)
    {
        AnsiConsole.Clear();

        var filterText = filter switch
        {
            TaskStatus.Pending => "Pending Tasks",
            TaskStatus.Completed => "Completed Tasks",
            TaskStatus.Expired => "Expired Tasks",
            _ => "All Tasks"
        };

        AnsiConsole.MarkupLine($"[green]{filterText}[/]");
        AnsiConsole.WriteLine();

        var tasks = _taskService.GetTasks(filter);
        if (tasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]No tasks.[/]");
        }
        else
        {
            var table = new Table()
                .RoundedBorder()
                .BorderColor(Color.Grey)
                .AddColumn(new TableColumn("ID").Centered().Width(4))
                .AddColumn(new TableColumn("Task").LeftAligned())
                .AddColumn(new TableColumn("Status").Centered().Width(12))
                .AddColumn(new TableColumn("Time Left").Centered().Width(14));

            foreach (var task in tasks)
            {
                var (statusText, statusColor) = GetStatusDisplay(task);
                var timeLeft = GetTimeLeftDisplay(task);
                var timeColor = GetTimeLeftColor(task);

                table.AddRow(
                    task.Id.ToString(),
                    Markup.Escape(task.Title),
                    $"[{statusColor}]{statusText}[/]",
                    $"[{timeColor}]{timeLeft}[/]"
                );
            }

            AnsiConsole.Write(table);
        }

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }

    private void HandleCompleteTask()
    {
        var pendingTasks = _taskService.GetTasks(TaskStatus.Pending);
        if (pendingTasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]No pending tasks.[/]");
            AnsiConsole.MarkupLine("[grey]Press any key...[/]");
            Console.ReadKey(true);
            return;
        }

        var choices = pendingTasks
            .Select(t => $"{t.Id}: {Markup.Escape(t.Title)} - {Markup.Escape(GetTimeLeftDisplay(t))} left")
            .ToList();
        choices.Add("Cancel");

        var selection = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[green]Select task to complete[/]")
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .AddChoices(choices));

        if (selection == "Cancel")
        {
            return;
        }

        var id = int.Parse(selection.Split(':')[0]);
        var success = _taskService.CompleteTask(id);

        if (success)
        {
            var quote = QuoteService.GetRandomCompletionQuote();
            AnsiConsole.MarkupLine($"[green]Completed.[/]");
            AnsiConsole.MarkupLine($"[grey]\"{quote}\"[/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]Failed to complete task.[/]");
        }

        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }

    private void HandleReviveTask()
    {
        var tokens = _taskService.GetTokensLeft();
        if (tokens <= 0)
        {
            AnsiConsole.MarkupLine("[red]No revive tokens left today. Reset at midnight.[/]");
            AnsiConsole.MarkupLine("[grey]Press any key...[/]");
            Console.ReadKey(true);
            return;
        }

        var expiredTasks = _taskService.GetTasks(TaskStatus.Expired);
        if (expiredTasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]No expired tasks to revive.[/]");
            AnsiConsole.MarkupLine("[grey]Press any key...[/]");
            Console.ReadKey(true);
            return;
        }

        var choices = expiredTasks
            .Select(t => $"{t.Id}: {Markup.Escape(t.Title)}")
            .ToList();
        choices.Add("Cancel");

        var selection = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]Select task to revive (10 min window)[/]")
                .PageSize(10)
                .HighlightStyle(new Style(Color.Yellow))
                .AddChoices(choices));

        if (selection == "Cancel")
        {
            return;
        }

        var id = int.Parse(selection.Split(':')[0]);
        var success = _taskService.ReviveTask(id);

        if (success)
        {
            AnsiConsole.MarkupLine("[yellow]Revived. 10 minutes on the clock.[/]");
            AnsiConsole.MarkupLine($"[grey]Tokens left: {_taskService.GetTokensLeft()}/2[/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]Revive failed.[/]");
        }

        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }

    private void HandleDeleteTask()
    {
        var allTasks = _taskService.GetAllTasks();
        if (allTasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]No tasks to delete.[/]");
            AnsiConsole.MarkupLine("[grey]Press any key...[/]");
            Console.ReadKey(true);
            return;
        }

        var choices = allTasks
            .Select(t => $"{t.Id}: {Markup.Escape(t.Title)} - {Markup.Escape(t.Status.ToString())}")
            .ToList();
        choices.Add("Cancel");

        var selection = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[red]Select task to delete[/]")
                .PageSize(10)
                .HighlightStyle(new Style(Color.Red))
                .AddChoices(choices));

        if (selection == "Cancel")
        {
            return;
        }

        var id = int.Parse(selection.Split(':')[0]);
        var confirm = AnsiConsole.Confirm($"Delete task {id}?", false);

        if (confirm)
        {
            var success = _taskService.DeleteTask(id);
            if (success)
            {
                AnsiConsole.MarkupLine("[green]Deleted.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Delete failed.[/]");
            }
        }

        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }

    private void HandleShowStats()
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[green]Statistics[/]");
        AnsiConsole.WriteLine();

        var (completed, expired, rate) = _taskService.GetStats();
        var streak = _taskService.GetCurrentStreak();
        var bestStreak = _taskService.GetBestStreak();
        var tokens = _taskService.GetTokensLeft();
        var pending = _taskService.GetTasks(TaskStatus.Pending).Count;

        var table = new Table()
            .RoundedBorder()
            .BorderColor(Color.Grey)
            .AddColumn("Metric")
            .AddColumn("Value");

        table.AddRow("Completed", $"[green]{completed}[/]");
        table.AddRow("Expired", $"[red]{expired}[/]");
        table.AddRow("Pending", $"[yellow]{pending}[/]");
        table.AddRow("Completion Rate", $"[cyan]{rate:F1}%[/]");
        table.AddRow("Current Streak", $"[green]{streak}[/]");
        table.AddRow("Best Streak", $"[green]{bestStreak}[/]");
        table.AddRow("Revive Tokens", $"[yellow]{tokens}/2[/]");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Press any key...[/]");
        Console.ReadKey(true);
    }
}