using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "14_Temperance", menuName = "Dice/Effects/14 Temperance")]
public class TemperanceEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        HashSet<int> unique = new HashSet<int>();
        // makes a unique list with numbers
        foreach (ScoredDie die in dice)
        {
            unique.Add(die.Value);
        }
        
        // if the count is equal to dice in play it gives points, in other cases it gives 0
        return unique.Count == context.DiceInPlay ? PointBonus : 0;

    }
}