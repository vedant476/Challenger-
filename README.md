# Challenger

A console to-do app where tasks have deadlines and missing them has consequences.

## What makes this different

Every task gets a time limit. The clock counts down in real time. If you don't finish before the deadline, the task **burns** — it's marked expired and you can't just check it off anymore.

You get **2 revive tokens per day** (reset at midnight). Spend one to bring a burned task back with a fresh 10-minute window. When tokens are gone, burned stays burned.

There's a **streak counter** — complete tasks on time and it goes up. Let even one expire and it resets to zero. Your best streak is saved forever.

## Features at a glance

- Add tasks with a title and time limit (minutes)
- See all tasks with live countdown timers
- Filter: all / pending / completed / expired
- Complete tasks before they expire
- Revive expired tasks (2 tokens/day)
- Delete tasks
- Statistics screen: completed, expired, completion rate, current streak, best streak, tokens left
- Everything saves automatically to a local JSON file

## Visual cues

- **Green** — plenty of time left (>50%)
- **Yellow** — getting tight (20–50%)
- **Red + ⚠** — under 20%, move now

## Quotes

Shows a random quote on startup, when you complete a task, and when something expires. Expired tasks get harsher quotes. All offline, 20+ in each category.

## Requirements

- .NET 8 SDK

## Run it

```bash
dotnet restore
dotnet run
```

## Controls

Arrow keys to navigate, Enter to select, type when prompted, Ctrl+C to quit.

## Where data lives

`%LocalAppData%\Challenger\tasks.json` — survives restarts, handles missing/corrupt files without crashing.

## Project structure

```
Challenger/
├── Models/       # TaskItem, TaskStatus, AppState
├── Services/     # TaskService, StorageService, QuoteService
├── UI/           # ConsoleUI (Spectre.Console)
├── Program.cs    # Wires everything together
├── Challenger.csproj
├── .gitignore
└── README.md
```

No logic in the UI layer. Clean separation.

## License

MIT