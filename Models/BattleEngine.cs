namespace PokeSim.Models;

public class BattleResult
{
    public string Message { get; set; } = string.Empty;
    public int Damage { get; set; } = 0;
    public bool IsCritical { get; set; } = false;
    public double TypeEffectiveness { get; set; } = 1.0;
    public bool MoveMissed { get; set; } = false;
    public StatusType? StatusInflicted { get; set; }
}

public class BattleAction
{
    public Creature Attacker { get; set; } = null!;
    public Creature Target { get; set; } = null!;
    public Move Move { get; set; } = null!;
    public int Priority => Move.Category == MoveCategory.Status ? 1 : 0;
}

public class BattleEngine
{
    private readonly Random _random;

    public BattleEngine()
    {
        _random = new Random();
    }

    public BattleEngine(int seed)
    {
        _random = new Random(seed);
    }

    public BattleResult ExecuteMove(Creature attacker, Creature defender, Move move)
    {
        var result = new BattleResult();

        if (!move.CanUse)
        {
            result.Message = $"{attacker.Name} tried to use {move.Name}, but it has no PP left!";
            return result;
        }

        // Check if attacker can move (status effects)
        if (!CanMove(attacker))
        {
            result.Message = GetStatusMoveMessage(attacker);
            return result;
        }

        move.UseMove();

        // Check accuracy
        if (!IsHit(move.Accuracy, attacker, defender))
        {
            result.MoveMissed = true;
            result.Message = $"{attacker.Name} used {move.Name}, but it missed!";
            return result;
        }

        if (move.Category == MoveCategory.Status)
        {
            return ExecuteStatusMove(attacker, defender, move);
        }
        else
        {
            return ExecuteAttackMove(attacker, defender, move);
        }
    }

    private BattleResult ExecuteAttackMove(Creature attacker, Creature defender, Move move)
    {
        var result = new BattleResult();
        
        // Calculate damage
        int damage = CalculateDamage(attacker, defender, move, out bool isCritical);
        result.IsCritical = isCritical;
        result.Damage = damage;

        // Apply type effectiveness
        double effectiveness = GetTypeEffectiveness(move.Type, defender);
        result.TypeEffectiveness = effectiveness;
        damage = (int)(damage * effectiveness);

        // Apply damage
        defender.TakeDamage(damage);

        // Build message
        result.Message = $"{attacker.Name} used {move.Name}!";
        
        if (isCritical)
        {
            result.Message += " A critical hit!";
        }

        if (effectiveness > 1.0)
        {
            result.Message += " It's super effective!";
        }
        else if (effectiveness < 1.0 && effectiveness > 0)
        {
            result.Message += " It's not very effective...";
        }
        else if (effectiveness == 0)
        {
            result.Message += " It has no effect!";
        }

        // Check for status infliction
        if (move.InflictsStatus.HasValue && move.StatusChance > 0)
        {
            if (_random.Next(100) < move.StatusChance)
            {
                defender.Status.Apply(move.InflictsStatus.Value, GetStatusDuration(move.InflictsStatus.Value));
                result.StatusInflicted = move.InflictsStatus.Value;
                result.Message += $" {defender.Name} was {GetStatusName(move.InflictsStatus.Value)}!";
            }
        }

        return result;
    }

    private BattleResult ExecuteStatusMove(Creature attacker, Creature defender, Move move)
    {
        var result = new BattleResult();
        result.Message = $"{attacker.Name} used {move.Name}!";

        // For now, status moves just inflict status if they have one
        if (move.InflictsStatus.HasValue)
        {
            defender.Status.Apply(move.InflictsStatus.Value, GetStatusDuration(move.InflictsStatus.Value));
            result.StatusInflicted = move.InflictsStatus.Value;
            result.Message += $" {defender.Name} was {GetStatusName(move.InflictsStatus.Value)}!";
        }

        return result;
    }

    private int CalculateDamage(Creature attacker, Creature defender, Move move, out bool isCritical)
    {
        // Critical hit check
        isCritical = _random.Next(24) == 0; // ~4.17% chance

        // Get attack and defense stats
        int attack = move.Category == MoveCategory.Physical ? 
            attacker.GetEffectiveAttack() : 
            attacker.GetEffectiveSpecialAttack();
            
        int defense = move.Category == MoveCategory.Physical ? 
            defender.GetEffectiveDefense() : 
            defender.GetEffectiveSpecialDefense();

        // STAB (Same Type Attack Bonus)
        double stab = (move.Type == attacker.PrimaryType || move.Type == attacker.SecondaryType) ? 1.5 : 1.0;

        // Critical hit multiplier
        double critMultiplier = isCritical ? 1.5 : 1.0;

        // Damage calculation (simplified Pokémon formula)
        double damage = ((((2.0 * attacker.Level / 5.0 + 2) * move.Power * attack / defense) / 50.0) + 2) * 
                       stab * critMultiplier;

        // Random factor (85-100%)
        damage *= (_random.NextDouble() * 0.15 + 0.85);

        return Math.Max(1, (int)damage);
    }

    private double GetTypeEffectiveness(ElementType moveType, Creature defender)
    {
        double effectiveness = TypeEffectiveness.GetEffectiveness(moveType, defender.PrimaryType);
        
        if (defender.SecondaryType.HasValue)
        {
            effectiveness *= TypeEffectiveness.GetEffectiveness(moveType, defender.SecondaryType.Value);
        }

        return effectiveness;
    }

    private bool IsHit(int accuracy, Creature attacker, Creature defender)
    {
        // Simplified accuracy calculation
        double hitChance = accuracy / 100.0;
        return _random.NextDouble() < hitChance;
    }

    private bool CanMove(Creature creature)
    {
        return creature.Status.Type switch
        {
            StatusType.Paralyzed => _random.Next(4) != 0, // 75% chance to move
            StatusType.Sleep => false,
            StatusType.Frozen => _random.Next(5) == 0, // 20% chance to thaw
            _ => true
        };
    }

    private string GetStatusMoveMessage(Creature creature)
    {
        return creature.Status.Type switch
        {
            StatusType.Paralyzed => $"{creature.Name} is paralyzed and can't move!",
            StatusType.Sleep => $"{creature.Name} is fast asleep!",
            StatusType.Frozen => $"{creature.Name} is frozen solid!",
            _ => $"{creature.Name} couldn't move!"
        };
    }

    private int GetStatusDuration(StatusType status)
    {
        return status switch
        {
            StatusType.Burn => 99, // Permanent until healed
            StatusType.Paralyzed => 99,
            StatusType.Poison => 99,
            StatusType.Sleep => _random.Next(1, 4), // 1-3 turns
            StatusType.Frozen => _random.Next(1, 5), // 1-4 turns
            _ => 0
        };
    }

    private string GetStatusName(StatusType status)
    {
        return status switch
        {
            StatusType.Burn => "burned",
            StatusType.Paralyzed => "paralyzed",
            StatusType.Poison => "poisoned",
            StatusType.Sleep => "put to sleep",
            StatusType.Frozen => "frozen",
            _ => "affected"
        };
    }

    public void ProcessStatusEffects(Creature creature, List<string> messages)
    {
        if (!creature.Status.IsActive || creature.IsFainted)
            return;

        switch (creature.Status.Type)
        {
            case StatusType.Burn:
                int burnDamage = Math.Max(1, creature.MaxHP / 16);
                creature.TakeDamage(burnDamage);
                messages.Add($"{creature.Name} is hurt by its burn!");
                break;

            case StatusType.Poison:
                int poisonDamage = Math.Max(1, creature.MaxHP / 8);
                creature.TakeDamage(poisonDamage);
                messages.Add($"{creature.Name} is hurt by poison!");
                break;
        }

        creature.Status.ReduceDuration();
        if (!creature.Status.IsActive)
        {
            messages.Add($"{creature.Name} recovered from {creature.Status.Type}!");
        }
    }

    public int DetermineSpeed(Creature creature1, Creature creature2)
    {
        int speed1 = creature1.GetEffectiveSpeed();
        int speed2 = creature2.GetEffectiveSpeed();

        if (speed1 > speed2) return 1;
        if (speed2 > speed1) return -1;
        return _random.Next(2) == 0 ? 1 : -1; // Random if tied
    }
}