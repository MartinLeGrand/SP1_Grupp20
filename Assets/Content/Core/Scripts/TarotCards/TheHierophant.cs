using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "5_TheHierophant", menuName = "Dice/Effects/5 The Hierophant")]
public class TheHierophantEffect : EffectDefinition, IEffectFlatBonus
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
    
        // gives +2 for how long the hashset is
        return unique.Count * PointBonus;

    }
}