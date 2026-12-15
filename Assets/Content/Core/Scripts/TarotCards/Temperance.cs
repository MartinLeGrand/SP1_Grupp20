using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "14_Temperance", menuName = "Dice/Effects/14 Temperance")]
public class TemperanceEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        HashSet<int> unique = new HashSet<int>();
        // makes a unique list with numbers
        foreach (ScoredDie die in dice)
        {
            unique.Add(die.Value);
        }
        
        // if the count is equal to 5 it gives +10, in other cases it gives 0
        return unique.Count == 5 ? 10 : 0;

    }
}