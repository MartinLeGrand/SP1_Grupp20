using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "14_Temperance", menuName = "Dice/Effects/14 Temperance")]
public class TemperanceEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        HashSet<int> unique = new HashSet<int>();
        foreach (ScoredDie die in dice)
        {
            unique.Add(die.Value);
        }

        return unique.Count == 5 ? 10 : 0;

    }
}