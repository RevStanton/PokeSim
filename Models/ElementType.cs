namespace PokeSim.Models;

public enum ElementType
{
    Normal,
    Fire,
    Water,
    Electric,
    Grass,
    Ice,
    Fighting,
    Poison,
    Ground,
    Flying,
    Psychic,
    Bug,
    Rock,
    Ghost,
    Dragon,
    Dark,
    Steel,
    Fairy
}

public static class TypeEffectiveness
{
    private static readonly Dictionary<(ElementType attacker, ElementType defender), double> _effectiveness = new()
    {
        // Fire
        { (ElementType.Fire, ElementType.Grass), 2.0 },
        { (ElementType.Fire, ElementType.Ice), 2.0 },
        { (ElementType.Fire, ElementType.Bug), 2.0 },
        { (ElementType.Fire, ElementType.Steel), 2.0 },
        { (ElementType.Fire, ElementType.Fire), 0.5 },
        { (ElementType.Fire, ElementType.Water), 0.5 },
        { (ElementType.Fire, ElementType.Rock), 0.5 },
        { (ElementType.Fire, ElementType.Dragon), 0.5 },
        
        // Water
        { (ElementType.Water, ElementType.Fire), 2.0 },
        { (ElementType.Water, ElementType.Ground), 2.0 },
        { (ElementType.Water, ElementType.Rock), 2.0 },
        { (ElementType.Water, ElementType.Water), 0.5 },
        { (ElementType.Water, ElementType.Grass), 0.5 },
        { (ElementType.Water, ElementType.Dragon), 0.5 },
        
        // Electric
        { (ElementType.Electric, ElementType.Water), 2.0 },
        { (ElementType.Electric, ElementType.Flying), 2.0 },
        { (ElementType.Electric, ElementType.Electric), 0.5 },
        { (ElementType.Electric, ElementType.Grass), 0.5 },
        { (ElementType.Electric, ElementType.Dragon), 0.5 },
        { (ElementType.Electric, ElementType.Ground), 0.0 },
        
        // Grass
        { (ElementType.Grass, ElementType.Water), 2.0 },
        { (ElementType.Grass, ElementType.Ground), 2.0 },
        { (ElementType.Grass, ElementType.Rock), 2.0 },
        { (ElementType.Grass, ElementType.Fire), 0.5 },
        { (ElementType.Grass, ElementType.Grass), 0.5 },
        { (ElementType.Grass, ElementType.Poison), 0.5 },
        { (ElementType.Grass, ElementType.Flying), 0.5 },
        { (ElementType.Grass, ElementType.Bug), 0.5 },
        { (ElementType.Grass, ElementType.Dragon), 0.5 },
        { (ElementType.Grass, ElementType.Steel), 0.5 },
        
        // Ice
        { (ElementType.Ice, ElementType.Grass), 2.0 },
        { (ElementType.Ice, ElementType.Ground), 2.0 },
        { (ElementType.Ice, ElementType.Flying), 2.0 },
        { (ElementType.Ice, ElementType.Dragon), 2.0 },
        { (ElementType.Ice, ElementType.Fire), 0.5 },
        { (ElementType.Ice, ElementType.Water), 0.5 },
        { (ElementType.Ice, ElementType.Ice), 0.5 },
        { (ElementType.Ice, ElementType.Steel), 0.5 },
        
        // Fighting
        { (ElementType.Fighting, ElementType.Normal), 2.0 },
        { (ElementType.Fighting, ElementType.Ice), 2.0 },
        { (ElementType.Fighting, ElementType.Rock), 2.0 },
        { (ElementType.Fighting, ElementType.Dark), 2.0 },
        { (ElementType.Fighting, ElementType.Steel), 2.0 },
        { (ElementType.Fighting, ElementType.Poison), 0.5 },
        { (ElementType.Fighting, ElementType.Flying), 0.5 },
        { (ElementType.Fighting, ElementType.Psychic), 0.5 },
        { (ElementType.Fighting, ElementType.Bug), 0.5 },
        { (ElementType.Fighting, ElementType.Fairy), 0.5 },
        { (ElementType.Fighting, ElementType.Ghost), 0.0 },
    };

    public static double GetEffectiveness(ElementType attackType, ElementType defendType)
    {
        return _effectiveness.GetValueOrDefault((attackType, defendType), 1.0);
    }
}