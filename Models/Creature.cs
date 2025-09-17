namespace PokeSim.Models;

public class CreatureStats
{
    public int HP { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int SpecialAttack { get; set; }
    public int SpecialDefense { get; set; }
    public int Speed { get; set; }

    public CreatureStats() { }

    public CreatureStats(int hp, int attack, int defense, int specialAttack, int specialDefense, int speed)
    {
        HP = hp;
        Attack = attack;
        Defense = defense;
        SpecialAttack = specialAttack;
        SpecialDefense = specialDefense;
        Speed = speed;
    }
}

public class Creature
{
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public ElementType PrimaryType { get; set; }
    public ElementType? SecondaryType { get; set; }
    public int Level { get; set; } = 50;
    
    // Stats
    public CreatureStats BaseStats { get; set; } = new();
    public CreatureStats CurrentStats { get; set; } = new();
    
    // Battle state
    public int CurrentHP { get; set; }
    public int MaxHP { get; set; }
    public StatusEffect Status { get; set; } = new();
    
    // Moves
    public List<Move> Moves { get; set; } = new();
    
    // Battle modifiers
    public int AttackStage { get; set; } = 0;
    public int DefenseStage { get; set; } = 0;
    public int SpecialAttackStage { get; set; } = 0;
    public int SpecialDefenseStage { get; set; } = 0;
    public int SpeedStage { get; set; } = 0;
    public int AccuracyStage { get; set; } = 0;
    public int EvasionStage { get; set; } = 0;

    public Creature()
    {
        CalculateStats();
    }

    public Creature(string name, string species, ElementType primaryType, ElementType? secondaryType,
                   CreatureStats baseStats, List<Move> moves, int level = 50)
    {
        Name = name;
        Species = species;
        PrimaryType = primaryType;
        SecondaryType = secondaryType;
        BaseStats = baseStats;
        Level = level;
        Moves = moves.Select(m => m.Clone()).ToList();
        CalculateStats();
    }

    private void CalculateStats()
    {
        // Simple stat calculation (not the exact Pokémon formula, but close)
        MaxHP = ((2 * BaseStats.HP * Level) / 100) + Level + 10;
        CurrentStats.Attack = ((2 * BaseStats.Attack * Level) / 100) + 5;
        CurrentStats.Defense = ((2 * BaseStats.Defense * Level) / 100) + 5;
        CurrentStats.SpecialAttack = ((2 * BaseStats.SpecialAttack * Level) / 100) + 5;
        CurrentStats.SpecialDefense = ((2 * BaseStats.SpecialDefense * Level) / 100) + 5;
        CurrentStats.Speed = ((2 * BaseStats.Speed * Level) / 100) + 5;
        CurrentStats.HP = MaxHP;
        
        CurrentHP = MaxHP;
    }

    public bool IsAlive => CurrentHP > 0;
    public bool IsFainted => CurrentHP <= 0;
    public double HPPercentage => MaxHP > 0 ? (double)CurrentHP / MaxHP : 0;

    public void TakeDamage(int damage)
    {
        CurrentHP = Math.Max(0, CurrentHP - damage);
    }

    public void Heal(int amount)
    {
        CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
    }

    public void FullHeal()
    {
        CurrentHP = MaxHP;
        Status.Clear();
        ResetStatStages();
        foreach (var move in Moves)
        {
            move.RestorePP();
        }
    }

    public void ResetStatStages()
    {
        AttackStage = 0;
        DefenseStage = 0;
        SpecialAttackStage = 0;
        SpecialDefenseStage = 0;
        SpeedStage = 0;
        AccuracyStage = 0;
        EvasionStage = 0;
    }

    public int GetEffectiveAttack()
    {
        return ApplyStatStage(CurrentStats.Attack, AttackStage);
    }

    public int GetEffectiveDefense()
    {
        return ApplyStatStage(CurrentStats.Defense, DefenseStage);
    }

    public int GetEffectiveSpecialAttack()
    {
        return ApplyStatStage(CurrentStats.SpecialAttack, SpecialAttackStage);
    }

    public int GetEffectiveSpecialDefense()
    {
        return ApplyStatStage(CurrentStats.SpecialDefense, SpecialDefenseStage);
    }

    public int GetEffectiveSpeed()
    {
        return ApplyStatStage(CurrentStats.Speed, SpeedStage);
    }

    private static int ApplyStatStage(int baseStat, int stage)
    {
        double multiplier = stage switch
        {
            -6 => 0.25,
            -5 => 0.28,
            -4 => 0.33,
            -3 => 0.40,
            -2 => 0.50,
            -1 => 0.67,
            0 => 1.0,
            1 => 1.5,
            2 => 2.0,
            3 => 2.5,
            4 => 3.0,
            5 => 3.5,
            6 => 4.0,
            _ => 1.0
        };
        return (int)(baseStat * multiplier);
    }

    public Creature Clone()
    {
        var clone = new Creature(Name, Species, PrimaryType, SecondaryType, BaseStats, Moves, Level);
        return clone;
    }
}