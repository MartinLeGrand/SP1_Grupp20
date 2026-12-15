using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "5_TheHierophant", menuName = "Dice/Effects/5 The Hierophant")]
public class TheHierophantEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        HashSet<int> unique = new HashSet<int>();
        foreach (ScoredDie die in dice)
        {
            unique.Add(die.Value);
        }

        return unique.Count * 2;

    }
}