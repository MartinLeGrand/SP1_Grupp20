using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "8_Strength", menuName = "Dice/Effects/8 Strength")]
public class StrengthEffect : EffectDefinition, IEffectWholeRollEffect
{
    public int WeightBonus;
    void IEffectWholeRollEffect.ModifyRoll(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        int lowestValue = 2147483647; // if i get forced to make this into a long i will be found dead
        ScoredDie previousLowestValue = null;
        foreach (ScoredDie die in dice)
        {
            if (die.Value < lowestValue)
            {
                lowestValue = die.Value;
                previousLowestValue = die;
            }
        }

        previousLowestValue.Weight = WeightBonus;

    }
}