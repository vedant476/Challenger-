using System.Collections.Generic;
using System.Linq;
using TaskStatus = Challenger.Models.TaskStatus;
using Challenger.Models;

namespace Challenger.Services;

public sealed class TaskService
{
    private readonly AppState _state;

    public TaskService(AppState state)
    {
        _state = state;
    }

    public IReadOnlyList<TaskItem> GetAllTasks() => _state.Tasks;

    public IReadOnlyList<TaskItem> GetTasks(TaskStatus? filter = null)
    {
        var tasks = _state.Tasks.AsEnumerable();

        if (filter.HasValue)
        {
            tasks = tasks.Where(t => t.Status == filter.Value);
        }

        return tasks.OrderBy(t => t.Status != TaskStatus.Pending)
                   .ThenBy(t => t.DeadlineUtc)
                   .ToList();
    }

    public TaskItem? GetTaskById(int id) => _state.Tasks.FirstOrDefault(t => t.Id == id);

    public int AddTask(string title, int timeLimitMinutes)
    {
        var newId = _state.Tasks.Count > 0 ? _state.Tasks.Max(t => t.Id) + 1 : 1;
        var task = new TaskItem(newId, title, timeLimitMinutes);
        _state.Tasks.Add(task);
        StorageService.Save(_state);
        return newId;
    }

    public bool CompleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task is null || task.Status != TaskStatus.Pending)
        {
            return false;
        }

        task.Status = TaskStatus.Completed;
        task.CompletedAtUtc = DateTimeOffset.UtcNow;
        _state.CurrentStreak++;
        if (_state.CurrentStreak > _state.BestStreak)
        {
            _state.BestStreak = _state.CurrentStreak;
        }
        StorageService.Save(_state);
        return true;
    }

    public bool DeleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task is null)
        {
            return false;
        }

        _state.Tasks.Remove(task);
        StorageService.Save(_state);
        return true;
    }

    public int CheckAndExpireOverdueTasks()
    {
        var now = DateTimeOffset.UtcNow;
        var expiredCount = 0;

        foreach (var task in _state.Tasks.Where(t => t.Status == TaskStatus.Pending && t.IsOverdue))
        {
            task.Status = TaskStatus.Expired;
            _state.CurrentStreak = 0;
            expiredCount++;
        }

        if (expiredCount > 0)
        {
            StorageService.Save(_state);
        }

        return expiredCount;
    }

    public bool ReviveTask(int id)
    {
        _state.ResetTokensIfNeeded();

        var task = GetTaskById(id);
        if (task is null || task.Status != TaskStatus.Expired)
        {
            return false;
        }

        if (_state.ReviveTokens <= 0)
        {
            return false;
        }

        task.Status = TaskStatus.Pending;
        task.DeadlineUtc = DateTimeOffset.UtcNow.AddMinutes(10);
        _state.ReviveTokens--;
        StorageService.Save(_state);
        return true;
    }

    public int GetTokensLeft()
    {
        _state.ResetTokensIfNeeded();
        return _state.ReviveTokens;
    }

    public (int CompletedCount, int ExpiredCount, double CompletionRate) GetStats()
    {
        var completed = _state.Tasks.Count(t => t.Status == TaskStatus.Completed);
        var expired = _state.Tasks.Count(t => t.Status == TaskStatus.Expired);
        var total = completed + expired;
        var rate = total > 0 ? (double)completed / total * 100 : 0;
        return (completed, expired, rate);
    }

    public int GetCurrentStreak() => _state.CurrentStreak;
    public int GetBestStreak() => _state.BestStreak;
}