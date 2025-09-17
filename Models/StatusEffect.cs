namespace PokeSim.Models;

public enum StatusType
{
    None,
    Burn,
    Paralyzed,
    Poison,
    Sleep,
    Frozen
}

public class StatusEffect
{
    public StatusType Type { get; set; } = StatusType.None;
    public int Duration { get; set; } = 0;

    public bool IsActive => Type != StatusType.None && Duration > 0;

    public void ReduceDuration()
    {
        if (Duration > 0)
        {
            Duration--;
            if (Duration <= 0)
            {
                Type = StatusType.None;
            }
        }
    }

    public void Apply(StatusType statusType, int duration)
    {
        if (Type == StatusType.None || statusType == Type)
        {
            Type = statusType;
            Duration = Math.Max(Duration, duration);
        }
    }

    public void Clear()
    {
        Type = StatusType.None;
        Duration = 0;
    }

    public string GetDescription()
    {
        return Type switch
        {
            StatusType.Burn => "Burned - loses HP each turn",
            StatusType.Paralyzed => "Paralyzed - may be unable to move",
            StatusType.Poison => "Poisoned - loses HP each turn",
            StatusType.Sleep => "Asleep - cannot move",
            StatusType.Frozen => "Frozen - cannot move",
            _ => ""
        };
    }
}