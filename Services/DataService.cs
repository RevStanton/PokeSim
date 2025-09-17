using PokeSim.Models;

namespace PokeSim.Services;

public class DataService
{
    private readonly List<Move> _allMoves;
    private readonly List<Creature> _allCreatures;

    public DataService()
    {
        _allMoves = InitializeMoves();
        _allCreatures = InitializeCreatures();
    }

    private List<Move> InitializeMoves()
    {
        return new List<Move>
        {
            // Normal moves
            new("Tackle", ElementType.Normal, MoveCategory.Physical, 40, 100, 35, 
                description: "A physical attack in which the user charges and slams into the target."),
            new("Quick Attack", ElementType.Normal, MoveCategory.Physical, 40, 100, 30,
                description: "The user lunges at the target at a speed that makes it almost invisible."),
            
            // Fire moves
            new("Ember", ElementType.Fire, MoveCategory.Special, 40, 100, 25, StatusType.Burn, 10,
                "Small flames are shot at the target. This may also leave the target with a burn."),
            new("Flamethrower", ElementType.Fire, MoveCategory.Special, 90, 100, 15, StatusType.Burn, 10,
                "The target is scorched with an intense blast of fire. This may also leave the target with a burn."),
            new("Fire Blast", ElementType.Fire, MoveCategory.Special, 110, 85, 5, StatusType.Burn, 10,
                "The target is attacked with an intense blast of all-consuming fire."),
            
            // Water moves
            new("Water Gun", ElementType.Water, MoveCategory.Special, 40, 100, 25,
                description: "The target is blasted with a forceful shot of water."),
            new("Bubble Beam", ElementType.Water, MoveCategory.Special, 65, 100, 20,
                description: "A spray of bubbles is forcefully ejected at the target."),
            new("Hydro Pump", ElementType.Water, MoveCategory.Special, 110, 80, 5,
                description: "The target is blasted by a huge volume of water launched under great pressure."),
            
            // Electric moves
            new("Thunder Shock", ElementType.Electric, MoveCategory.Special, 40, 100, 30, StatusType.Paralyzed, 10,
                "A jolt of electricity crashes down on the target. This may also leave the target with paralysis."),
            new("Thunderbolt", ElementType.Electric, MoveCategory.Special, 90, 100, 15, StatusType.Paralyzed, 10,
                "A strong electric blast crashes down on the target. This may also leave the target with paralysis."),
            new("Thunder", ElementType.Electric, MoveCategory.Special, 110, 70, 10, StatusType.Paralyzed, 30,
                "A wicked thunderbolt is dropped on the target. This may also leave the target with paralysis."),
            
            // Grass moves
            new("Vine Whip", ElementType.Grass, MoveCategory.Physical, 45, 100, 25,
                description: "The target is struck with slender whips generated from the user's body."),
            new("Razor Leaf", ElementType.Grass, MoveCategory.Physical, 55, 95, 25,
                description: "Sharp-edged leaves are launched to slash at the target."),
            new("Solar Beam", ElementType.Grass, MoveCategory.Special, 120, 100, 10,
                description: "A two-turn attack. The user gathers light, then blasts a bundled beam on the second turn."),
            
            // Status moves
            new("Thunder Wave", ElementType.Electric, MoveCategory.Status, 0, 90, 20, StatusType.Paralyzed, 100,
                "The user launches a weak jolt of electricity that paralyzes the target."),
            new("Will-O-Wisp", ElementType.Fire, MoveCategory.Status, 0, 85, 15, StatusType.Burn, 100,
                "The user shoots a sinister, bluish-white flame at the target to inflict a burn."),
            new("Sleep Powder", ElementType.Grass, MoveCategory.Status, 0, 75, 15, StatusType.Sleep, 100,
                "The user scatters a big cloud of sleep-inducing dust around the target.")
        };
    }

    private List<Creature> InitializeCreatures()
    {
        var creatures = new List<Creature>();

        // Fire-type starter
        var charmanderMoves = new List<Move>
        {
            GetMove("Tackle")!,
            GetMove("Ember")!,
            GetMove("Flamethrower")!,
            GetMove("Fire Blast")!
        };
        creatures.Add(new Creature(
            "Charmander", "Lizard Pokémon", ElementType.Fire, null,
            new CreatureStats(39, 52, 43, 60, 50, 65),
            charmanderMoves));

        // Water-type starter
        var squirtleMoves = new List<Move>
        {
            GetMove("Tackle")!,
            GetMove("Water Gun")!,
            GetMove("Bubble Beam")!,
            GetMove("Hydro Pump")!
        };
        creatures.Add(new Creature(
            "Squirtle", "Tiny Turtle Pokémon", ElementType.Water, null,
            new CreatureStats(44, 48, 65, 50, 64, 43),
            squirtleMoves));

        // Grass-type starter
        var bulbasaurMoves = new List<Move>
        {
            GetMove("Tackle")!,
            GetMove("Vine Whip")!,
            GetMove("Razor Leaf")!,
            GetMove("Sleep Powder")!
        };
        creatures.Add(new Creature(
            "Bulbasaur", "Seed Pokémon", ElementType.Grass, ElementType.Poison,
            new CreatureStats(45, 49, 49, 65, 65, 45),
            bulbasaurMoves));

        // Electric-type
        var pikachuMoves = new List<Move>
        {
            GetMove("Quick Attack")!,
            GetMove("Thunder Shock")!,
            GetMove("Thunderbolt")!,
            GetMove("Thunder Wave")!
        };
        creatures.Add(new Creature(
            "Pikachu", "Mouse Pokémon", ElementType.Electric, null,
            new CreatureStats(35, 55, 40, 50, 50, 90),
            pikachuMoves));

        // Normal-type
        var eeveeeMoves = new List<Move>
        {
            GetMove("Tackle")!,
            GetMove("Quick Attack")!,
            GetMove("Thunder Shock")!,
            GetMove("Ember")!
        };
        creatures.Add(new Creature(
            "Eevee", "Evolution Pokémon", ElementType.Normal, null,
            new CreatureStats(55, 55, 50, 45, 65, 55),
            eeveeeMoves));

        // Fire/Flying dual-type
        var charizardMoves = new List<Move>
        {
            GetMove("Tackle")!,
            GetMove("Ember")!,
            GetMove("Flamethrower")!,
            GetMove("Fire Blast")!
        };
        creatures.Add(new Creature(
            "Charizard", "Flame Pokémon", ElementType.Fire, ElementType.Flying,
            new CreatureStats(78, 84, 78, 109, 85, 100),
            charizardMoves));

        return creatures;
    }

    public Move? GetMove(string name)
    {
        return _allMoves.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Clone();
    }

    public List<Move> GetAllMoves()
    {
        return _allMoves.Select(m => m.Clone()).ToList();
    }

    public Creature? GetCreature(string name)
    {
        return _allCreatures.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Clone();
    }

    public List<Creature> GetAllCreatures()
    {
        return _allCreatures.Select(c => c.Clone()).ToList();
    }

    public List<Creature> GetRandomTeam(int size = 3)
    {
        var allCreatures = GetAllCreatures();
        var team = new List<Creature>();
        var random = new Random();

        for (int i = 0; i < Math.Min(size, allCreatures.Count); i++)
        {
            var creature = allCreatures[random.Next(allCreatures.Count)];
            team.Add(creature);
            allCreatures.Remove(allCreatures.First(c => c.Name == creature.Name));
        }

        return team;
    }
}