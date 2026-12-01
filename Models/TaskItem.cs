using System.Text.Json.Serialization;

namespace Challenger.Models;

public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset DeadlineUtc { get; set; }
    public TaskStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }

    [JsonIgnore]
    public TimeSpan TimeRemaining => DeadlineUtc - DateTimeOffset.UtcNow;

    [JsonIgnore]
    public bool IsOverdue => Status == TaskStatus.Pending && DateTimeOffset.UtcNow >= DeadlineUtc;

    [JsonIgnore]
    public double TotalMinutes => (DeadlineUtc - CreatedAtUtc).TotalMinutes;

    [JsonIgnore]
    public double ElapsedMinutes => (DateTimeOffset.UtcNow - CreatedAtUtc).TotalMinutes;

    [JsonIgnore]
    public double ProgressPercent => TotalMinutes > 0
        ? Math.Clamp((ElapsedMinutes / TotalMinutes) * 100, 0, 100)
        : 0;

    public TaskItem() { }

    public TaskItem(int id, string title, int timeLimitMinutes)
    {
        Id = id;
        Title = title.Trim();
        CreatedAtUtc = DateTimeOffset.UtcNow;
        DeadlineUtc = CreatedAtUtc.AddMinutes(timeLimitMinutes);
        Status = TaskStatus.Pending;
    }
}