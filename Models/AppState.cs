using System.Text.Json.Serialization;

namespace Challenger.Models;

public sealed class AppState
{
    public List<TaskItem> Tasks { get; set; } = [];
    public int ReviveTokens { get; set; } = 2;
    public int CurrentStreak { get; set; } = 0;
    public int BestStreak { get; set; } = 0;
    public DateTimeOffset LastTokenResetDateUtc { get; set; } = DateTimeOffset.UtcNow.Date;

    [JsonIgnore]
    public DateTimeOffset LastTokenResetLocalDate => LastTokenResetDateUtc.ToLocalTime().Date;

    [JsonIgnore]
    public DateTimeOffset TodayLocalDate => DateTimeOffset.Now.Date;

    [JsonIgnore]
    public bool ShouldResetTokens => TodayLocalDate > LastTokenResetLocalDate;

    public AppState() { }

    public void ResetTokensIfNeeded()
    {
        if (ShouldResetTokens)
        {
            ReviveTokens = 2;
            LastTokenResetDateUtc = TodayLocalDate.ToUniversalTime();
        }
    }
}