// context given to each effect for calculating some stuff

public class ScoringContext
{
    public readonly EffectContext Context;
    public readonly int DiceInBag;
    public readonly int DiceInPlay;
    public readonly int RevolverBulletCount;
    
    public int DeckSize => DiceInBag + DiceInPlay;

    public ScoringContext(EffectContext context, int diceInBag, int diceInPlay, int revolverBulletCount)
    {
        Context = context;
        DiceInBag = diceInBag;
        DiceInPlay = diceInPlay;
        RevolverBulletCount = revolverBulletCount;
    }
}