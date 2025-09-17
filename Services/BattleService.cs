using PokeSim.Models;

namespace PokeSim.Services;

public enum BattleMode
{
    OneVsOne,
    ThreeVsThree
}

public enum BattleState
{
    NotStarted,
    SelectingMove,
    ProcessingTurn,
    BattleEnded
}

public class BattleService
{
    private readonly BattleEngine _battleEngine;
    private readonly DataService _dataService;

    public BattleMode Mode { get; private set; }
    public BattleState State { get; private set; } = BattleState.NotStarted;
    
    public List<Creature> Player1Team { get; private set; } = new();
    public List<Creature> Player2Team { get; private set; } = new();
    
    public Creature? CurrentPlayer1Creature => Player1Team.FirstOrDefault(c => c.IsAlive);
    public Creature? CurrentPlayer2Creature => Player2Team.FirstOrDefault(c => c.IsAlive);
    
    public List<string> BattleLog { get; private set; } = new();
    public string? Winner { get; private set; }

    public event Action? StateChanged;

    public BattleService(BattleEngine battleEngine, DataService dataService)
    {
        _battleEngine = battleEngine;
        _dataService = dataService;
    }

    public void StartBattle(BattleMode mode, List<Creature>? player1Team = null, List<Creature>? player2Team = null)
    {
        Mode = mode;
        State = BattleState.SelectingMove;
        Winner = null;
        BattleLog.Clear();

        int teamSize = mode == BattleMode.OneVsOne ? 1 : 3;

        Player1Team = player1Team?.Take(teamSize).ToList() ?? _dataService.GetRandomTeam(teamSize);
        Player2Team = player2Team?.Take(teamSize).ToList() ?? _dataService.GetRandomTeam(teamSize);

        // Ensure all creatures are at full health
        foreach (var creature in Player1Team.Concat(Player2Team))
        {
            creature.FullHeal();
        }

        BattleLog.Add($"Battle started! {Mode}");
        BattleLog.Add($"Player 1 sends out {CurrentPlayer1Creature?.Name}!");
        BattleLog.Add($"Player 2 sends out {CurrentPlayer2Creature?.Name}!");

        NotifyStateChanged();
    }

    public void ExecuteTurn(Move player1Move, Move? player2Move = null)
    {
        if (State != BattleState.SelectingMove || CurrentPlayer1Creature == null || CurrentPlayer2Creature == null)
            return;

        State = BattleState.ProcessingTurn;
        NotifyStateChanged();

        // AI selects move for player 2 if not provided
        if (player2Move == null)
        {
            player2Move = SelectAIMove(CurrentPlayer2Creature);
        }

        var actions = new List<BattleAction>
        {
            new() { Attacker = CurrentPlayer1Creature, Target = CurrentPlayer2Creature, Move = player1Move },
            new() { Attacker = CurrentPlayer2Creature, Target = CurrentPlayer1Creature, Move = player2Move }
        };

        // Determine turn order by speed
        int speedComparison = _battleEngine.DetermineSpeed(CurrentPlayer1Creature, CurrentPlayer2Creature);
        if (speedComparison < 0) // Player 2 is faster
        {
            actions.Reverse();
        }

        // Execute actions
        foreach (var action in actions)
        {
            if (action.Attacker.IsFainted || action.Target.IsFainted)
                continue;

            var result = _battleEngine.ExecuteMove(action.Attacker, action.Target, action.Move);
            BattleLog.Add(result.Message);

            if (action.Target.IsFainted)
            {
                BattleLog.Add($"{action.Target.Name} fainted!");
                HandleFaintedCreature(action.Target);
            }
        }

        // Process status effects
        var statusMessages = new List<string>();
        _battleEngine.ProcessStatusEffects(CurrentPlayer1Creature, statusMessages);
        _battleEngine.ProcessStatusEffects(CurrentPlayer2Creature, statusMessages);
        BattleLog.AddRange(statusMessages);

        // Check for fainted creatures after status damage
        if (CurrentPlayer1Creature?.IsFainted == true)
        {
            BattleLog.Add($"{CurrentPlayer1Creature.Name} fainted from status effects!");
            HandleFaintedCreature(CurrentPlayer1Creature);
        }
        
        if (CurrentPlayer2Creature?.IsFainted == true)
        {
            BattleLog.Add($"{CurrentPlayer2Creature.Name} fainted from status effects!");
            HandleFaintedCreature(CurrentPlayer2Creature);
        }

        // Check for battle end
        if (IsBattleOver())
        {
            State = BattleState.BattleEnded;
            Winner = DetermineWinner();
            BattleLog.Add($"Battle ended! {Winner} wins!");
        }
        else
        {
            State = BattleState.SelectingMove;
        }

        NotifyStateChanged();
    }

    private void HandleFaintedCreature(Creature faintedCreature)
    {
        bool isPlayer1Creature = Player1Team.Contains(faintedCreature);
        var team = isPlayer1Creature ? Player1Team : Player2Team;
        var playerName = isPlayer1Creature ? "Player 1" : "Player 2";

        // Move fainted creature to end of team
        team.Remove(faintedCreature);
        team.Add(faintedCreature);

        // Send out next creature if available
        var nextCreature = team.FirstOrDefault(c => c.IsAlive);
        if (nextCreature != null)
        {
            BattleLog.Add($"{playerName} sends out {nextCreature.Name}!");
        }
    }

    private Move SelectAIMove(Creature aiCreature)
    {
        var availableMoves = aiCreature.Moves.Where(m => m.CanUse).ToList();
        if (!availableMoves.Any())
        {
            return aiCreature.Moves.First(); // Shouldn't happen, but fallback
        }

        // Simple AI: prefer higher power moves, but add some randomness
        var random = new Random();
        var weightedMoves = availableMoves
            .Select(m => new { Move = m, Weight = m.Power + random.Next(20) })
            .OrderByDescending(m => m.Weight)
            .ToList();

        return weightedMoves.First().Move;
    }

    private bool IsBattleOver()
    {
        return !Player1Team.Any(c => c.IsAlive) || !Player2Team.Any(c => c.IsAlive);
    }

    private string DetermineWinner()
    {
        if (Player1Team.Any(c => c.IsAlive))
            return "Player 1";
        if (Player2Team.Any(c => c.IsAlive))
            return "Player 2";
        return "Draw";
    }

    public bool CanSelectMove(Creature creature, Move move)
    {
        return creature.IsAlive && move.CanUse;
    }

    public List<Creature> GetAliveCreatures(List<Creature> team)
    {
        return team.Where(c => c.IsAlive).ToList();
    }

    public List<Creature> GetFaintedCreatures(List<Creature> team)
    {
        return team.Where(c => c.IsFainted).ToList();
    }

    private void NotifyStateChanged()
    {
        StateChanged?.Invoke();
    }
}