using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "6_TheLovers", menuName = "Dice/Effects/6 The Lovers")]
public class TheLoversEffect : EffectDefinition ,IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        Dictionary<int, int> duplicates = new Dictionary<int, int>();
        foreach (ScoredDie die in dice)
        {
            if (!duplicates.TryAdd(die.Value, 1))
            {
                duplicates[die.Value]++;
            }
        }
        int total = 0;
        foreach (int key in duplicates.Keys)
        {
            if (duplicates[key] != 1)
            {
                total += duplicates[key];
            }
        }

        return total;
    }
    
}