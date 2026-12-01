using System.Collections.Generic;

namespace Challenger.Services;

public static class QuoteService
{
    private static readonly Random Random = new();
    private static readonly string[] CompletionQuotes =
    [
        "Done is better than perfect.",
        "Action breeds clarity.",
        "Discipline beats motivation.",
        "One task at a time.",
        "Finish what you start.",
        "Progress, not perfection.",
        "Consistency compounds.",
        "Execute the plan.",
        "No zero days.",
        "Ship it.",
        "Momentum is earned.",
        "Small wins build big wins.",
        "Focus on the next step.",
        "Done beats perfect.",
        "Keep the streak alive.",
        "You showed up. That matters.",
        "Next.",
        "Completion is a habit.",
        "Trust the process.",
        "Move to the next one."
    ];

    private static readonly string[] ExpiryQuotes =
    [
        "Time's up. Task burned.",
        "Deadline missed. No extensions.",
        "Expired. The clock doesn't negotiate.",
        "Burned. Learn. Move on.",
        "You had the time. You didn't use it.",
        "Missed deadline. Streak broken.",
        "Time ran out. So did the task.",
        "Expired. No revive without a token.",
        "Deadline passed. Consequence applied.",
        "The window closed. Next time, act faster.",
        "Burned. Two tokens a day. Choose wisely.",
        "Time expired. Discipline failed.",
        "Missed it. The cost is real.",
        "Deadline gone. Task gone.",
        "You hesitated. It expired.",
        "No time left. No task left.",
        "Expired. The streak resets to zero.",
        "Burned. Make the next one count.",
        "Deadline missed. No second chances free.",
        "Time out. Task lost."
    ];

    private static readonly string[] StartupQuotes =
    [
        "What gets scheduled gets done.",
        "Your time is your only real asset.",
        "Deadlines create urgency. Urgency creates action.",
        "Two revive tokens. Use them wisely.",
        "Streaks are built one task at a time.",
        "The clock is running. Start.",
        "Pending tasks don't complete themselves.",
        "Focus on what expires next.",
        "Discipline is choosing what you want now over what you want most.",
        "Every minute counts. Literally.",
        "No task survives without attention.",
        "Your streak is on the line.",
        "Burned tasks don't come back free.",
        "Plan the work. Work the plan.",
        "Time pressure sharpens focus.",
        "What's the next deadline?",
        "Completed tasks build momentum.",
        "Expired tasks teach hard lessons.",
        "Two tokens. Twenty-four hours. Choose.",
        "The list doesn't shrink itself."
    ];

    public static string GetRandomCompletionQuote()
    {
        return CompletionQuotes[Random.Next(CompletionQuotes.Length)];
    }

    public static string GetRandomExpiryQuote()
    {
        return ExpiryQuotes[Random.Next(ExpiryQuotes.Length)];
    }

    public static string GetRandomStartupQuote()
    {
        return StartupQuotes[Random.Next(StartupQuotes.Length)];
    }
}