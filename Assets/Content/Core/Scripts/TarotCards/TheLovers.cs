using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "6_TheLovers", menuName = "Dice/Effects/6 The Lovers")]
public class TheLoversEffect : EffectDefinition ,IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        Dictionary<int, int> duplicates = new Dictionary<int, int>();
        // sets them in a list to be used for later
        foreach (ScoredDie die in dice)
        {
            // tries to add a key with value one, if it already exist it adds one to the value
            if (!duplicates.TryAdd(die.Value, 1))
            {
                duplicates[die.Value]++;
            }
        }
        int total = 0;
        // looks through all the keys
        foreach (int key in duplicates.Keys)
        {
            // if the value of that key is not 1 it adds to total that amount of times it has come up
            if (duplicates[key] != 1)
            {
                total += duplicates[key];
            }
        }
        // return the total
        return total * PointBonus;
    }
    
}