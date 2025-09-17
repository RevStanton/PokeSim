namespace PokeSim.Models;

public enum MoveCategory
{
    Physical,
    Special,
    Status
}

public class Move
{
    public string Name { get; set; } = string.Empty;
    public ElementType Type { get; set; }
    public MoveCategory Category { get; set; }
    public int Power { get; set; }
    public int Accuracy { get; set; }
    public int MaxPP { get; set; }
    public int CurrentPP { get; set; }
    public StatusType? InflictsStatus { get; set; }
    public int StatusChance { get; set; } = 0;
    public string Description { get; set; } = string.Empty;

    public Move()
    {
        CurrentPP = MaxPP;
    }

    public Move(string name, ElementType type, MoveCategory category, int power, int accuracy, int maxPP, 
               StatusType? inflictsStatus = null, int statusChance = 0, string description = "")
    {
        Name = name;
        Type = type;
        Category = category;
        Power = power;
        Accuracy = accuracy;
        MaxPP = maxPP;
        CurrentPP = maxPP;
        InflictsStatus = inflictsStatus;
        StatusChance = statusChance;
        Description = description;
    }

    public bool CanUse => CurrentPP > 0;

    public void UseMove()
    {
        if (CurrentPP > 0)
        {
            CurrentPP--;
        }
    }

    public void RestorePP(int amount = -1)
    {
        if (amount < 0)
        {
            CurrentPP = MaxPP;
        }
        else
        {
            CurrentPP = Math.Min(CurrentPP + amount, MaxPP);
        }
    }

    public Move Clone()
    {
        return new Move(Name, Type, Category, Power, Accuracy, MaxPP, InflictsStatus, StatusChance, Description);
    }
}